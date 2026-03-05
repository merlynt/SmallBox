using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Tienda.Models
{
    public class Paquete
    {
        [Key]
        public int PaqueteId { get; set; }

        [Required]
        public string Codigo { get; set; }

        [Required]
        public int EnvioId { get; set; }

        [ForeignKey("EnvioId")]

        [Required]

        public int CategoriaId { get; set; }

        [ForeignKey("CategoriaId")]

        public Envio Envio { get; set; }
        public Categoria Categoria { get; set; }

        [Required]
        [Column(TypeName = "decimal(12,2)")]
        public decimal Peso { get; set; }
    }
}
