using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;
using System.Diagnostics;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var hoy = DateTime.Today;

            ViewBag.TotalProductos = await _context.Productos.CountAsync();
            ViewBag.TotalClientes = await _context.Clientes.CountAsync();
            ViewBag.VentasHoy = await _context.Ventas.Where(v => v.FechaVenta.Date == hoy).CountAsync();
            ViewBag.IngresoHoy = await _context.Ventas.Where(v => v.FechaVenta.Date == hoy).SumAsync(v => (decimal?)v.MontoTotal) ?? 0;
            ViewBag.ProductosBajoStock = await _context.Productos.Where(p => p.Stock <= 10).CountAsync();
            ViewBag.TotalVentas = await _context.Ventas.CountAsync();

            var ultimasVentas = await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.FechaVenta)
                .Take(5)
                .ToListAsync();

            ViewBag.UltimasVentas = ultimasVentas;

            var productosBajoStock = await _context.Productos
                .Include(p => p.Categoria)
                .Where(p => p.Stock <= 10)
                .OrderBy(p => p.Stock)
                .Take(5)
                .ToListAsync();

            ViewBag.ListaProductosBajoStock = productosBajoStock;

            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
