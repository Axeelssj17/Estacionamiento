namespace Estacionamiento
{
    public class Bicicleta : Vehiculo
    {
        public string Tipo { get; }
        public string Material { get; }

        public Bicicleta(int id, string duenio, string tipo, string material)
            : base(id, duenio)
        {
            Tipo = tipo;
            Material = material;
        }

        public override decimal ObtenerTarifaDiaria() => Tarifas.Bicicleta;

        public override string ToString() =>
            $"{base.ToString()} - Tipo: Bicicleta - Categoría: {Tipo} - Material: {Material} - Tarifa: {ObtenerTarifaDiaria()}";
    }
}