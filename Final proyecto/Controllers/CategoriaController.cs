using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class CategoriaController : Controller
    {
        private readonly AppDbContext _context;
        public CategoriaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Categoria> lista = await _context.Categorias.ToListAsync();
            return View(lista);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Categoria categoria)
        {
            await _context.Categorias.AddAsync(categoria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Categoria categoria = await _context.Categorias.FirstAsync(d => d.ID_Categoria == id);
            return View(categoria);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Editar(Categoria categoria)
        {
            _context.Categorias.Update(categoria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Categoria categoria = await _context.Categorias.FirstAsync(d => d.ID_Categoria == id);
            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
