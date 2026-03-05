using System.ComponentModel.DataAnnotations;

namespace Tienda.Models
{
    public class EstadosEnvio
    {
        [Key]
        public int EstadoEnvioId { get; set; }

        [Required]
        [StringLength(50)]
        public string NombreEstado { get; set; }

        [StringLength(100)]
        public string Descripcion { get; set; }

        public ICollection<Envio> Envios { get; set; }
    }
}
