using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ProductoController : Controller
    {
        private readonly AppDbContext _context;
        public ProductoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista(string buscar, int pagina = 1)
        {
            int pageSize = 15;
            if (pagina < 1) pagina = 1;

            IQueryable<Producto> query = _context.Productos.Include(e => e.Categoria);
            if (!string.IsNullOrWhiteSpace(buscar))
            {
                buscar = buscar.Trim();
                query = query.Where(p => p.NombreProducto.Contains(buscar) || p.Descripcion.Contains(buscar));
            }

            int totalRecords = await query.CountAsync();
            int totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
            if (totalPages > 0 && pagina > totalPages) pagina = totalPages;

            List<Producto> lista = await query
                .OrderBy(p => p.ID_Producto)
                .Skip((pagina - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.Buscar = buscar;
            ViewBag.PaginaActual = pagina;
            ViewBag.TotalPaginas = totalPages;
            ViewBag.TotalRegistros = totalRecords;
            ViewBag.PageSize = pageSize;

            return View(lista);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Categorias = _context.Categorias.ToList();
            return View();
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Producto producto)
        {
            if (producto.PrecioVenta < producto.PrecioCompra)
            {
                ModelState.AddModelError("", "El precio de venta no puede ser menor al precio de compra.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = _context.Categorias.ToList();
                return View(producto);
            }

            producto.Estado = true;
            await _context.Productos.AddAsync(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Producto producto = await _context.Productos.FirstAsync(d => d.ID_Producto == id);
            ViewBag.Categorias = _context.Categorias.ToList();
            return View(producto);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Editar(Producto producto)
        {
            if (producto.PrecioVenta < producto.PrecioCompra)
            {
                ModelState.AddModelError("", "El precio de venta no puede ser menor al precio de compra.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Categorias = _context.Categorias.ToList();
                return View(producto);
            }

            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Producto producto = await _context.Productos.FirstAsync(d => d.ID_Producto == id);
            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> CambiarEstado(int id)
        {
            Producto producto = await _context.Productos.FirstAsync(d => d.ID_Producto == id);
            producto.Estado = !producto.Estado;
            _context.Productos.Update(producto);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
