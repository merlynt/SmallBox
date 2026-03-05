using System.ComponentModel.DataAnnotations;

namespace Tienda.Models
{
    public class Departamento
    {
        [Key]
        public int IdDepartamento { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreDepartamento { get; set; }

        public ICollection<Sucursal> Sucursales { get; set; }

    }
}
