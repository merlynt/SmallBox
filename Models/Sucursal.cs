using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tienda.Models
{
    public class Sucursal
    {
        [Key]
       public int SucursalId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreSucursal { get; set; }


        [Required]
        public int DepartamentoId { get; set; }

        [ForeignKey("DepartamentoId")]

        public Departamento Departamento { get; set; }
        public ICollection<Envio> Envios { get; set; }



    }
}
