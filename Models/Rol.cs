using System.ComponentModel.DataAnnotations;

namespace Tienda.Models
{
    public class Rol
    {
        [Key]
        public int RolId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreRol { get; set; }

        [StringLength(100)]

        public string Descripcion { get; set; }

        public ICollection<Usuario> Usuarios { get; set; }

    }
}
