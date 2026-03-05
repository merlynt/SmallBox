using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.SignalR;

namespace Tienda.Models
{
    public class Envio
    {
        [Key]
        public int EnvioId { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [ForeignKey("UsuarioId")]

        public Usuario Usuario { get; set; }

        [Required]
        public int DestinatarioId { get; set; }

        [ForeignKey("DestinatarioId")]
        public Destinatario Destinatario { get; set; }
 

        [Required]
        public int EstadoEnvioId { get; set; }

        [ForeignKey("EstadoEnvioId")]

        public EstadosEnvio EstadoEnvio { get; set; }

        [Required]

        public int SucursalId { get; set; }

        [ForeignKey("SucursalId")]

        public Sucursal Sucursal { get; set; }


        [Required]

        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        [Required]
        public DateTime FechaEntrega { get; set; } 


        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Costo { get; set; }

        public ICollection<Paquete> Paquetes { get; set; }
        public ICollection<Pago> Pagos { get; set; }

     



    }
}
