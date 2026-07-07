using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Final_proyecto.Data;
using Final_proyecto.Models;

namespace Final_proyecto.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class DetalleVentaController : Controller
    {
        private readonly AppDbContext _context;
        public DetalleVentaController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpPost]
        public async Task<IActionResult> Nuevo(DetalleVenta detalle)
        {
            // Obtener producto para precio y validar stock
            var producto = await _context.Productos.FirstAsync(p => p.ID_Producto == detalle.Producto_ID);

            if (detalle.Cantidad <= 0)
            {
                return RedirectToAction("Detalle", "Venta", new { id = detalle.Venta_ID });
            }

            if (detalle.Cantidad > producto.Stock)
            {
                TempData["Error"] = $"Stock insuficiente. Disponible: {producto.Stock}";
                return RedirectToAction("Detalle", "Venta", new { id = detalle.Venta_ID });
            }

            detalle.PrecioUnitario = producto.PrecioVenta;
            detalle.Subtotal = detalle.Cantidad * detalle.PrecioUnitario;

            // Descontar stock
            producto.Stock -= detalle.Cantidad;
            _context.Productos.Update(producto);

            await _context.DetalleVentas.AddAsync(detalle);
            await _context.SaveChangesAsync();

            // Recalcular total de la venta
            var venta = await _context.Ventas
                .Include(v => v.Detalles)
                .FirstAsync(v => v.ID_Venta == detalle.Venta_ID);
            venta.MontoTotal = venta.Detalles.Sum(d => d.Subtotal);
            _context.Ventas.Update(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction("Detalle", "Venta", new { id = detalle.Venta_ID });
        }

        [Authorize(Roles = "Administrador,Gerente,Cajero")]
        [HttpGet]
        public async Task<IActionResult> Eliminar(int id)
        {
            DetalleVenta detalle = await _context.DetalleVentas.FirstAsync(d => d.ID_DetalleVenta == id);
            int ventaId = detalle.Venta_ID;

            // Restaurar stock
            var producto = await _context.Productos.FirstAsync(p => p.ID_Producto == detalle.Producto_ID);
            producto.Stock += detalle.Cantidad;
            _context.Productos.Update(producto);

            _context.DetalleVentas.Remove(detalle);
            await _context.SaveChangesAsync();

            // Recalcular total
            var venta = await _context.Ventas
                .Include(v => v.Detalles)
                .FirstAsync(v => v.ID_Venta == ventaId);
            venta.MontoTotal = venta.Detalles.Sum(d => d.Subtotal);
            _context.Ventas.Update(venta);
            await _context.SaveChangesAsync();

            return RedirectToAction("Detalle", "Venta", new { id = ventaId });
        }
    }
}
