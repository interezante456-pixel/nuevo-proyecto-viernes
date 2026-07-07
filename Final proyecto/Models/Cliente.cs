using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Cliente
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Cliente { get; set; }

        [Required, StringLength(50)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]+$", ErrorMessage = "Los nombres solo deben contener letras.")]
        public string Nombres { get; set; }

        [Required, StringLength(50)]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑüÜ\s]+$", ErrorMessage = "Los apellidos solo deben contener letras.")]
        public string Apellidos { get; set; }

        [Required, StringLength(10)]
        public string TipoDocumento { get; set; } // DNI o RUC

        [Required, StringLength(11)]
        [RegularExpression(@"^\d{8}$|^(10|20)\d{9}$",
            ErrorMessage = "DNI debe tener 8 dígitos o RUC debe tener 11 dígitos y empezar con 10 o 20")]
        public string NumeroDocumento { get; set; }

        [Required, StringLength(9)]
        [RegularExpression(@"^(?!(\d)\1{8})9\d{8}$",
            ErrorMessage = "El teléfono debe tener 9 dígitos, empezar con 9 y no ser un número repetido como 999999999")]
        public string Telefono { get; set; }

        [StringLength(100)]
        public string? Correo { get; set; }

        [StringLength(200)]
        public string? Direccion { get; set; }

        public ICollection<Venta>? Ventas { get; set; }
    }
}
