using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class VentaController : Controller
    {
        private readonly AppDbContext _context;
        public VentaController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Lista()
        {
            List<Venta> lista = await _context.Ventas
                .Include(v => v.Cliente)
                .OrderByDescending(v => v.FechaVenta)
                .ToListAsync();
            return View(lista);
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpGet]
        public async Task<IActionResult> Nueva()
        {
            ViewBag.Clientes = await _context.Clientes.Where(c => c.ID_Cliente != 1).ToListAsync();
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> BuscarProductos(string q)
        {
            if (string.IsNullOrWhiteSpace(q))
                return Json(new List<object>());

            var productos = await _context.Productos
                .Where(p => p.NombreProducto.Contains(q) && p.Stock > 0 && p.Estado)
                .Take(20)
                .Select(p => new {
                    id = p.ID_Producto,
                    nombre = p.NombreProducto,
                    precio = p.PrecioVenta,
                    stock = p.Stock
                })
                .ToListAsync();

            return Json(productos);
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Nueva(
            int[] productoIds, 
            int[] cantidades, 
            decimal[] precios, 
            string tipoComprobante, 
            string? clienteNombres, 
            string? numeroDocumento, 
            string? telefono)
        {
            if (productoIds == null || productoIds.Length == 0)
            {
                TempData["Error"] = "Debe agregar al menos un producto a la venta.";
                await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                return View();
            }

            if (cantidades.Length != productoIds.Length || precios.Length != productoIds.Length)
            {
                TempData["Error"] = "Datos inconsistentes en los productos.";
                await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                return View();
            }

            int clienteId = 1; // Default: Público General

            // Validar y asociar/crear cliente
            if (tipoComprobante == "Factura")
            {
                if (string.IsNullOrWhiteSpace(clienteNombres) || string.IsNullOrWhiteSpace(numeroDocumento) || string.IsNullOrWhiteSpace(telefono))
                {
                    TempData["Error"] = "Para emitir una Factura es obligatorio Razón Social, RUC y Teléfono Celular.";
                    await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                    return View();
                }

                if (numeroDocumento.Length != 11 || (!numeroDocumento.StartsWith("10") && !numeroDocumento.StartsWith("20")))
                {
                    TempData["Error"] = "El RUC de la factura debe tener 11 dígitos y empezar con 10 o 20.";
                    await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                    return View();
                }

                if (!System.Text.RegularExpressions.Regex.IsMatch(telefono, @"^(?!(\d)\1{8})9\d{8}$"))
                {
                    TempData["Error"] = "El celular debe tener 9 dígitos, empezar con 9 y no ser repetido.";
                    await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                    return View();
                }

                var existente = await _context.Clientes.FirstOrDefaultAsync(c => c.NumeroDocumento == numeroDocumento && c.TipoDocumento == "RUC");
                if (existente != null)
                {
                    // Actualizar Razón Social y Teléfono Celular si cambiaron
                    existente.Nombres = clienteNombres.Trim();
                    existente.Telefono = telefono.Trim();
                    _context.Clientes.Update(existente);
                    clienteId = existente.ID_Cliente;
                }
                else
                {
                    var nuevoCliente = new Cliente
                    {
                        Nombres = clienteNombres.Trim(),
                        Apellidos = "",
                        TipoDocumento = "RUC",
                        NumeroDocumento = numeroDocumento.Trim(),
                        Telefono = telefono.Trim(),
                        Correo = "",
                        Direccion = ""
                    };
                    await _context.Clientes.AddAsync(nuevoCliente);
                    await _context.SaveChangesAsync();
                    clienteId = nuevoCliente.ID_Cliente;
                }
            }
            else // "Boleta"
            {
                if (!string.IsNullOrWhiteSpace(clienteNombres))
                {
                    string nombreLimpio = clienteNombres.Trim();
                    var existente = await _context.Clientes.FirstOrDefaultAsync(c => c.Nombres == nombreLimpio && c.TipoDocumento == "DNI");
                    if (existente != null)
                    {
                        clienteId = existente.ID_Cliente;
                    }
                    else
                    {
                        var random = new Random();
                        string dniAuto = random.Next(10000000, 99999999).ToString();
                        while (await _context.Clientes.AnyAsync(c => c.NumeroDocumento == dniAuto))
                        {
                            dniAuto = random.Next(10000000, 99999999).ToString();
                        }

                        var nuevoCliente = new Cliente
                        {
                            Nombres = nombreLimpio,
                            Apellidos = "",
                            TipoDocumento = "DNI",
                            NumeroDocumento = dniAuto,
                            Telefono = "900000000",
                            Correo = "",
                            Direccion = ""
                        };
                        await _context.Clientes.AddAsync(nuevoCliente);
                        await _context.SaveChangesAsync();
                        clienteId = nuevoCliente.ID_Cliente;
                    }
                }
                else
                {
                    var publicoDoc = await _context.Clientes.FirstOrDefaultAsync(c => c.NumeroDocumento == "00000000" && c.TipoDocumento == "DNI");
                    if (publicoDoc != null)
                    {
                        clienteId = publicoDoc.ID_Cliente;
                    }
                    else
                    {
                        var newPG = new Cliente
                        {
                            Nombres = "Público",
                            Apellidos = "General",
                            TipoDocumento = "DNI",
                            NumeroDocumento = "00000000",
                            Telefono = "900000000",
                            Correo = "publico@general.com",
                            Direccion = "Tienda Principal"
                        };
                        await _context.Clientes.AddAsync(newPG);
                        await _context.SaveChangesAsync();
                        clienteId = newPG.ID_Cliente;
                    }
                }
            }

            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // Auto-generar Número de Comprobante correlativo
                string prefijo = tipoComprobante == "Boleta" ? "B001-" : "F001-";
                var ultimaVenta = await _context.Ventas
                    .Where(v => v.TipoComprobante == tipoComprobante && v.NumeroComprobante.StartsWith(prefijo))
                    .OrderByDescending(v => v.NumeroComprobante)
                    .FirstOrDefaultAsync();

                int correlativo = 1;
                if (ultimaVenta != null)
                {
                    string numeroStr = ultimaVenta.NumeroComprobante.Replace(prefijo, "");
                    if (int.TryParse(numeroStr, out int ultimoCorrelativo))
                    {
                        correlativo = ultimoCorrelativo + 1;
                    }
                }
                string numeroComprobante = prefijo + correlativo.ToString("D8");

                decimal total = 0;
                var detalles = new List<DetalleVenta>();

                for (int i = 0; i < productoIds.Length; i++)
                {
                    var producto = await _context.Productos.FindAsync(productoIds[i]);
                    if (producto == null)
                    {
                        TempData["Error"] = "Uno de los productos seleccionados no existe.";
                        await transaction.RollbackAsync();
                        await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                        return View();
                    }

                    int cant = cantidades[i];
                    if (cant <= 0)
                    {
                        TempData["Error"] = $"La cantidad para {producto.NombreProducto} debe ser mayor a cero.";
                        await transaction.RollbackAsync();
                        await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                        return View();
                    }

                    if (producto.Stock < cant)
                    {
                        TempData["Error"] = $"Stock insuficiente para {producto.NombreProducto}. Stock disponible: {producto.Stock}";
                        await transaction.RollbackAsync();
                        await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                        return View();
                    }

                    // Descontar Stock
                    producto.Stock -= cant;
                    _context.Productos.Update(producto);

                    decimal subtotal = cant * precios[i];
                    total += subtotal;

                    detalles.Add(new DetalleVenta
                    {
                        Producto_ID = producto.ID_Producto,
                        Cantidad = cant,
                        PrecioUnitario = precios[i],
                        Subtotal = subtotal
                    });
                }

                var venta = new Venta
                {
                    TipoComprobante = tipoComprobante,
                    NumeroComprobante = numeroComprobante,
                    FechaVenta = DateTime.Now,
                    MontoTotal = total,
                    Cliente_ID = clienteId,
                    Usuario_ID = HttpContext.Session.GetInt32("IdUsuario") ?? 1,
                    Detalles = detalles
                };

                await _context.Ventas.AddAsync(venta);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                TempData["Success"] = "Venta registrada con éxito. Comprobante: " + numeroComprobante;
                return RedirectToAction(nameof(Lista));
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                TempData["Error"] = "Error al registrar la venta: " + ex.Message;
                await RestaurarEstadoVenta(productoIds, cantidades, precios, tipoComprobante, clienteNombres, numeroDocumento, telefono);
                return View();
            }
        }

        private async Task RestaurarEstadoVenta(
            int[]? productoIds, 
            int[]? cantidades, 
            decimal[]? precios, 
            string tipoComprobante, 
            string? clienteNombres, 
            string? numeroDocumento, 
            string? telefono)
        {
            ViewBag.TipoComprobante = tipoComprobante;
            ViewBag.ClienteNombres = clienteNombres;
            ViewBag.NumeroDocumento = numeroDocumento;
            ViewBag.Telefono = telefono;

            var restoredItems = new List<object>();
            if (productoIds != null && cantidades != null && precios != null)
            {
                for (int i = 0; i < productoIds.Length; i++)
                {
                    var prod = await _context.Productos.FindAsync(productoIds[i]);
                    if (prod != null)
                    {
                        restoredItems.Add(new {
                            id = prod.ID_Producto,
                            nombre = prod.NombreProducto,
                            precio = precios.Length > i ? precios[i] : prod.PrecioVenta,
                            stockMaximo = prod.Stock,
                            cantidad = cantidades.Length > i ? cantidades[i] : 1
                        });
                    }
                }
            }
            ViewBag.RestoredCart = System.Text.Json.JsonSerializer.Serialize(restoredItems);
        }

        [HttpGet]
        public async Task<IActionResult> Detalle(int id)
        {
            Venta venta = await _context.Ventas
                .Include(v => v.Cliente)
                .Include(v => v.Detalles)
                    .ThenInclude(d => d.Producto)
                .FirstAsync(v => v.ID_Venta == id);

            return View(venta);
        }

        [Authorize(Roles = "Administrador,Gerente")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            Venta venta = await _context.Ventas
                .Include(v => v.Detalles)
                .FirstAsync(v => v.ID_Venta == id);

            // Restaurar stock de productos
            foreach (var detalle in venta.Detalles)
            {
                var producto = await _context.Productos.FirstAsync(p => p.ID_Producto == detalle.Producto_ID);
                producto.Stock += detalle.Cantidad;
                _context.Productos.Update(producto);
            }

            _context.DetalleVentas.RemoveRange(venta.Detalles);
            _context.Ventas.Remove(venta);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Lista));
        }
    }
}
