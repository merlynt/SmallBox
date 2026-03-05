using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Tienda.Models.Interfaces;

namespace Tienda.Models
{
    public class Usuario : IAuditable
    {
        [Key]
        public int UsuarioId { get; set; }

        [Required]
        [StringLength(45)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(45)]
        public string Apellido { get; set; }

        [Required]
        [StringLength(45)]
        public string Email { get; set; }

        [Required]
        [StringLength(45)]
        public string clave { get; set; }

        [Required]
        [StringLength(45)]
        public string Telefono { get; set; }

        [Required]

        [StringLength(100)]
        public string Direccion { get; set; }

        [Required]

        public ICollection<Envio> Envios { get; set; }

        public Rol Rol { get; set; }
        public int RolId { get; set; }

        [ForeignKey("RolId")]

        [Required]

        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
    }
}
