using System.ComponentModel.DataAnnotations;

namespace Tienda.Models
{
    public class EstadosPago
    {
        [Key]
        public int EstadoEnvioId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreEstado { get; set; }

        [StringLength(100)]
        public string Descripcion { get; set; }

        public ICollection<Pago> Pagos { get; set; }
    }
}
