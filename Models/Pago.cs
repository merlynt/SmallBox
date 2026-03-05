using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Tienda.Models.Interfaces;

namespace Tienda.Models
{
    public class Pago:IAuditable
    {
        [Key]
        public int pagoId { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Monto_neto { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Comision { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Monto_total { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaPago { get; set; }

        [Required]
        public string MetodoPago { get; set; }

        [Required]
        public Envio Envio { get; set; }

        [ForeignKey("EnvioId")]
        public int EnvioId { get; set; }

        [Required]
        public int EstadosPagosId { get; set; }

        [ForeignKey("EstadosPagosId")]
        public EstadosPago EstadoPago { get; set; }
        public string CreadoPor { get; set; }
        public DateTime FechaCreacion { get; set; }
        public string ModificadoPor { get; set; }
        public DateTime? FechaModificacion { get; set; }
       
    }
}
