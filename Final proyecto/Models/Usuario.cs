using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Usuario
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Usuario { get; set; }
        [Required, StringLength(50)]
        public string NomCompleto { get; set; }
        [Required, StringLength(50)]
        public string NomUsuario { get; set; }
        [Required, StringLength(50)]
        public string CorreoUsuario { get; set; }
        [Required, StringLength(100)]
        public string Contraseña { get; set; }
        [Required]
        public bool Estado { get; set; }
        public int Rol_ID { get; set; }
        public Rol Rol { get; set; }
    }
}
