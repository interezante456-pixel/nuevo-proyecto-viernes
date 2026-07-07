using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;
using Final_proyecto.ViewModels;

namespace Final_proyecto.Controllers
{
    [Authorize(Roles = "Administrador")]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class UsuarioController : Controller
    {
        private readonly AppDbContext _context;
        public UsuarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Usuario> lista = await _context.Usuarios.Include(e => e.Rol).ToListAsync();
            return View(lista);
        }

        [HttpGet]
        public IActionResult Nuevo()
        {
            ViewBag.Roles = _context.Roles.ToList();
            return View(nameof(Editar));
        }

        [HttpPost]
        public async Task<IActionResult> Nuevo(UsuarioVM usuarioVM)
        {
            if (usuarioVM.Contraseña != usuarioVM.RepiteContraseña)
            {
                ViewBag.Roles = _context.Roles.ToList();
                ViewData["Mensaje"] = "Las contraseñas no coinciden";
                return View(nameof(Editar));
            }

            Usuario usuario = new Usuario()
            {
                NomUsuario = usuarioVM.NomUsuario,
                NomCompleto = usuarioVM.NomCompleto,
                CorreoUsuario = usuarioVM.CorreoUsuario,
                Contraseña = usuarioVM.Contraseña,
                Estado = usuarioVM.Estado,
                Rol_ID = usuarioVM.Rol_ID
            };

            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();

            if (usuario.ID_Usuario != 0) return RedirectToAction(nameof(Lista));

            ViewBag.Roles = _context.Roles.ToList();
            ViewData["Mensaje"] = "El usuario no se pudo crear";
            return View(nameof(Editar));
        }

        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Usuario usuario = await _context.Usuarios.FirstAsync(d => d.ID_Usuario == id);
            ViewBag.Roles = _context.Roles.ToList();
            return View(usuario);
        }

        [HttpPost]
        public async Task<IActionResult> Editar(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Usuario usuario = await _context.Usuarios.FirstAsync(d => d.ID_Usuario == id);
            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
