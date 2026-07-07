using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Rol
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Rol { get; set; }
        [Required, StringLength(50)]
        public string NomRol { get; set; }
        public ICollection<Usuario> Usuarios { get; set; }
    }
}
