using System;

namespace Estacionamiento
{
    public abstract class Vehiculo
    {
        public int Id { get; }
        public string Dueno { get; }

        protected Vehiculo(int id, string duenio)
        {
            Id = id;
            Dueno = duenio;
        }

        public abstract decimal ObtenerTarifaDiaria();

        public override string ToString()
        {
            return $"Id: {Id} - Dueño: {Dueno}";
        }
    }
}
