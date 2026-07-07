using Microsoft.EntityFrameworkCore;
using Final_proyecto.Models;

namespace Final_proyecto.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Producto> Productos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Venta> Ventas { get; set; }
        public DbSet<DetalleVenta> DetalleVentas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Usuario → Rol
            modelBuilder.Entity<Usuario>()
                .HasOne(u => u.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(u => u.Rol_ID);

            // Producto → Categoria
            modelBuilder.Entity<Producto>()
                .HasOne(p => p.Categoria)
                .WithMany(c => c.Productos)
                .HasForeignKey(p => p.Categoria_ID);

            // Venta → Cliente
            modelBuilder.Entity<Venta>()
                .HasOne(v => v.Cliente)
                .WithMany(c => c.Ventas)
                .HasForeignKey(v => v.Cliente_ID);

            // DetalleVenta → Venta
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Venta)
                .WithMany(v => v.Detalles)
                .HasForeignKey(d => d.Venta_ID);

            // DetalleVenta → Producto
            modelBuilder.Entity<DetalleVenta>()
                .HasOne(d => d.Producto)
                .WithMany(p => p.Detalles)
                .HasForeignKey(d => d.Producto_ID);

            base.OnModelCreating(modelBuilder);

            // Seed Roles
            modelBuilder.Entity<Rol>().HasData(
                new Rol { ID_Rol = 1, NomRol = "Administrador" },
                new Rol { ID_Rol = 2, NomRol = "Gerente" },
                new Rol { ID_Rol = 3, NomRol = "Cajero" }
            );

            // Seed Admin User
            modelBuilder.Entity<Usuario>().HasData(
                new Usuario 
                { 
                    ID_Usuario = 1, 
                    NomCompleto = "Administrador del Sistema", 
                    NomUsuario = "admin", 
                    CorreoUsuario = "admin@micholo.com", 
                    Contraseña = "admin123", 
                    Estado = true, 
                    Rol_ID = 1 
                }
            );

            // Seed Default Client (Público General)
            modelBuilder.Entity<Cliente>().HasData(
                new Cliente
                {
                    ID_Cliente = 1,
                    Nombres = "Público",
                    Apellidos = "General",
                    TipoDocumento = "DNI",
                    NumeroDocumento = "00000000",
                    Telefono = "900000000",
                    Correo = "publico@general.com",
                    Direccion = "Tienda Principal"
                }
            );

            // Seed Categorias
            modelBuilder.Entity<Categoria>().HasData(
                new Categoria { ID_Categoria = 1, NombreCategoria = "Lácteos", Descripcion = "Leche, queso, yogurt y derivados" },
                new Categoria { ID_Categoria = 2, NombreCategoria = "Bebidas", Descripcion = "Gaseosas, jugos, agua y bebidas" },
                new Categoria { ID_Categoria = 3, NombreCategoria = "Snacks", Descripcion = "Galletas, papas, dulces y golosinas" },
                new Categoria { ID_Categoria = 4, NombreCategoria = "Limpieza", Descripcion = "Detergentes, lejía, jabones" },
                new Categoria { ID_Categoria = 5, NombreCategoria = "Abarrotes", Descripcion = "Arroz, azúcar, aceite, fideos" },
                new Categoria { ID_Categoria = 6, NombreCategoria = "Frutas y Verduras", Descripcion = "Productos frescos del día" }
            );
        }
    }
}
