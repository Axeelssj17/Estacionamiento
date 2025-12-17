namespace Estacionamiento
{
    public class Camioneta : Vehiculo
    {
        public decimal CapacidadKg { get; }
        public bool Es4x4 { get; }

        public Camioneta(int id, string duenio, decimal capacidadKg, bool es4x4)
            : base(id, duenio)
        {
            CapacidadKg = capacidadKg;
            Es4x4 = es4x4;
        }

        public override decimal ObtenerTarifaDiaria() => Tarifas.Camioneta;

        public override string ToString() =>
            $"{base.ToString()} - Tipo: Camioneta - Capacidad: {CapacidadKg}kg - 4x4: {Es4x4} - Tarifa: {ObtenerTarifaDiaria()}";
    }
}