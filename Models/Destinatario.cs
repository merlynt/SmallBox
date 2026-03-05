using System.ComponentModel.DataAnnotations;

namespace Tienda.Models
{
    public class Destinatario
    {
        [Key]
        public int DestinatarioId { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Apellido { get; set; }

        [Required]
        public string Telefono { get; set; }

        [Required]
        [StringLength(100)]

        public string Direccion { get; set; }

        [Required]
        [StringLength(50)]

        public string email { get; set; }


        public ICollection<Envio> Envios { get; set; }

    }
}
