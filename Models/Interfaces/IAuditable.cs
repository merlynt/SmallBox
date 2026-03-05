namespace Tienda.Models.Interfaces
{
    public interface IAuditable
    {
        string CreadoPor { get; set; }
        DateTime FechaCreacion { get; set; }
        string ModificadoPor { get; set; }
        DateTime? FechaModificacion { get; set; }
    }
}
