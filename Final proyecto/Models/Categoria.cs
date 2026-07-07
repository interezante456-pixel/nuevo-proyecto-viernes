using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Final_proyecto.Models
{
    public class Categoria
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ID_Categoria { get; set; }
        [Required, StringLength(50)]
        public string NombreCategoria { get; set; }
        [StringLength(200)]
        public string Descripcion { get; set; }
        public ICollection<Producto> Productos { get; set; }
    }
}
