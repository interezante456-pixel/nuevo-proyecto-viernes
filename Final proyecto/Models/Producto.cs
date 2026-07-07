using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Producto
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Producto { get; set; }
        [Required, StringLength(100)]
        public string NombreProducto { get; set; }
        [StringLength(200)]
        public string? Descripcion { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioCompra { get; set; }
        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal PrecioVenta { get; set; }
        [Required]
        public int Stock { get; set; }
        public bool Estado { get; set; } = true;
        public int Categoria_ID { get; set; }
        public Categoria? Categoria { get; set; }
        public ICollection<DetalleVenta>? Detalles { get; set; }
    }
}
