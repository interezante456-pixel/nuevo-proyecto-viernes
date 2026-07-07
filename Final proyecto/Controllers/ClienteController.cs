using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class ClienteController : Controller
    {
        private readonly AppDbContext _context;
        public ClienteController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Cliente> lista = await _context.Clientes.ToListAsync();
            return View(lista);
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpGet]
        public IActionResult Nuevo()
        {
            return View();
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                ViewData["Mensaje"] = errors;
                return View(cliente);
            }

            // Validar tipo de documento vs número
            if (cliente.TipoDocumento == "DNI" && cliente.NumeroDocumento.Length != 8)
            {
                ViewData["Mensaje"] = "El DNI debe tener exactamente 8 dígitos";
                return View(cliente);
            }
            if (cliente.TipoDocumento == "RUC")
            {
                if (cliente.NumeroDocumento.Length != 11)
                {
                    ViewData["Mensaje"] = "El RUC debe tener exactamente 11 dígitos";
                    return View(cliente);
                }
                if (!cliente.NumeroDocumento.StartsWith("10") && !cliente.NumeroDocumento.StartsWith("20"))
                {
                    ViewData["Mensaje"] = "El RUC debe empezar con 10 (persona natural) o 20 (empresa)";
                    return View(cliente);
                }
            }

            // Validar duplicado de documento
            var existe = await _context.Clientes.AnyAsync(c => c.NumeroDocumento == cliente.NumeroDocumento);
            if (existe)
            {
                ViewData["Mensaje"] = "Ya existe un cliente con ese número de documento";
                return View(cliente);
            }

            await _context.Clientes.AddAsync(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Editar(int id)
        {
            Cliente cliente = await _context.Clientes.FirstAsync(d => d.ID_Cliente == id);
            return View(cliente);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpPost]
        public async Task<IActionResult> Editar(Cliente cliente)
        {
            if (!ModelState.IsValid)
            {
                var errors = string.Join(" | ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                ViewData["Mensaje"] = errors;
                return View(cliente);
            }

            // Validar tipo de documento vs número
            if (cliente.TipoDocumento == "DNI" && cliente.NumeroDocumento.Length != 8)
            {
                ViewData["Mensaje"] = "El DNI debe tener exactamente 8 dígitos";
                return View(cliente);
            }
            if (cliente.TipoDocumento == "RUC")
            {
                if (cliente.NumeroDocumento.Length != 11)
                {
                    ViewData["Mensaje"] = "El RUC debe tener exactamente 11 dígitos";
                    return View(cliente);
                }
                if (!cliente.NumeroDocumento.StartsWith("10") && !cliente.NumeroDocumento.StartsWith("20"))
                {
                    ViewData["Mensaje"] = "El RUC debe empezar con 10 (persona natural) o 20 (empresa)";
                    return View(cliente);
                }
            }

            _context.Clientes.Update(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Cliente cliente = await _context.Clientes.FirstAsync(d => d.ID_Cliente == id);
            _context.Clientes.Remove(cliente);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
