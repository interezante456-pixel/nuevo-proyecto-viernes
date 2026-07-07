using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Final_proyecto.Data;
using Final_proyecto.Models;
using Final_proyecto.ViewModels;

namespace Final_proyecto.Controllers
{
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class AccesoController : Controller
    {
        private readonly AppDbContext _context;
        public AccesoController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Login(LoginVM loginVM)
        {
            Usuario? usuario = await _context.Usuarios
                .Include(u => u.Rol)
                .FirstOrDefaultAsync(u => u.CorreoUsuario == loginVM.Correo && u.Contraseña == loginVM.Contraseña);

            if (usuario == null)
            {
                ViewData["Mensaje"] = "Correo o contraseña incorrectos";
                return View();
            }

            if (!usuario.Estado)
            {
                ViewData["Mensaje"] = "Su cuenta está desactivada. Contacte al administrador.";
                return View();
            }

            var claims = new List<Claim>()
            {
                new Claim(ClaimTypes.Name, usuario.NomUsuario),
                new Claim(ClaimTypes.Email, usuario.CorreoUsuario),
                new Claim(ClaimTypes.Role, usuario.Rol.NomRol),
                new Claim("IdUsuario", usuario.ID_Usuario.ToString()),
                new Claim("NomCompleto", usuario.NomCompleto)
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            var properties = new AuthenticationProperties()
            {
                AllowRefresh = true,
                IsPersistent = true
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                properties);

            HttpContext.Session.SetString("Usuario", usuario.NomUsuario);
            HttpContext.Session.SetString("NomCompleto", usuario.NomCompleto);
            HttpContext.Session.SetString("Rol", usuario.Rol.NomRol);
            HttpContext.Session.SetInt32("IdUsuario", usuario.ID_Usuario);

            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult Registro()
        {
            return RedirectToAction(nameof(Login));
        }

        [HttpPost]
        public IActionResult Registro(UsuarioVM usuarioVM)
        {
            return RedirectToAction(nameof(Login));
        }

        [HttpGet]
        public IActionResult AccesoDenegado()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            HttpContext.Session.Clear();
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }
    }
}
