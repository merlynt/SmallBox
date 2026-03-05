using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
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

        [ValidateNever]

        public ICollection<Envio> Envios { get; set; }

        public Rol? Rol { get; set; }

        [Required]
        [ForeignKey("RolId")]

        [ValidateNever]
        public int RolId { get; set; }


        [ValidateNever]
        public string? CreadoPor { get; set; }

        [ValidateNever]
        public DateTime FechaCreacion { get; set; }
        [ValidateNever]
        public string? ModificadoPor { get; set; }
        [ValidateNever]
        public DateTime? FechaModificacion { get; set; }
    }
}
