using System;

namespace Estacionamiento
{
    public class Auto : Vehiculo
    {
        public int Puertas { get; }
        public string Combustible { get; }

        public Auto(int id, string duenio, int puertas, string combustible)
            : base(id, duenio)
        {
            Puertas = puertas;
            Combustible = combustible;
        }

        public override decimal ObtenerTarifaDiaria() => Tarifas.Auto;

        public override string ToString() =>
            $"{base.ToString()} - Tipo: Auto - Puertas: {Puertas} - Combustible: {Combustible} - Tarifa: {ObtenerTarifaDiaria()}";
    }
}
