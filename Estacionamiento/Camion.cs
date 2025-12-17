namespace Estacionamiento
{
    public class Camion : Vehiculo
    {
        public int Ejes { get; }
        public decimal PesoMaxKg { get; }

        public Camion(int id, string duenio, int ejes, decimal pesoMaxKg)
            : base(id, duenio)
        {
            Ejes = ejes;
            PesoMaxKg = pesoMaxKg;
        }

        public override decimal ObtenerTarifaDiaria() => Tarifas.Camion;

        public override string ToString() =>
            $"{base.ToString()} - Tipo: Camión - Ejes: {Ejes} - Peso max: {PesoMaxKg}kg - Tarifa: {ObtenerTarifaDiaria()}";
    }
}