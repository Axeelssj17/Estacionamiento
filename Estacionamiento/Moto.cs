namespace Estacionamiento
{
    public class Moto : Vehiculo
    {
        public int Cilindrada { get; }
        public string Tipo { get; }

        public Moto(int id, string duenio, int cilindrada, string tipo)
            : base(id, duenio)
        {
            Cilindrada = cilindrada;
            Tipo = tipo;
        }

        public override decimal ObtenerTarifaDiaria() => Tarifas.Moto;

        public override string ToString() =>
            $"{base.ToString()} - Tipo: Moto - Cilindrada: {Cilindrada}cc - Categoría: {Tipo} - Tarifa: {ObtenerTarifaDiaria()}";
    }
}