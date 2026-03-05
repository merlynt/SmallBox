namespace Tienda.Models
{
    public class Departamento
    {
        public int IdDepartamento { get; set; }

        public string NombreDepartamento { get; set; }

        public ICollection<Sucursal> Sucursales { get; set; }

    }
}
