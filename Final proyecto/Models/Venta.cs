using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Venta
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Venta { get; set; }

        [Required, StringLength(20)]
        public string TipoComprobante { get; set; } // Boleta o Factura

        [Required, StringLength(20)]
        public string NumeroComprobante { get; set; }

        [Required]
        public DateTime FechaVenta { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MontoTotal { get; set; }

        public int Cliente_ID { get; set; }
        public Cliente Cliente { get; set; }

        public int Usuario_ID { get; set; }

        public ICollection<DetalleVenta> Detalles { get; set; }
    }
}
