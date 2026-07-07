using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class RolController : Controller
    {
        private readonly AppDbContext _context;
        public RolController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Rol> lista = await _context.Roles.ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(Rol rol)
        {
            await _context.Roles.AddAsync(rol);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Rol rol = await _context.Roles.FirstAsync(d => d.ID_Rol == id);
            return View(rol);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Rol rol)
        {
            _context.Roles.Update(rol);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Rol rol = await _context.Roles.FirstAsync(d => d.ID_Rol == id);
            _context.Roles.Remove(rol);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
