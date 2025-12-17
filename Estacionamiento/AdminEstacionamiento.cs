using System.Collections.Generic;

namespace Estacionamiento
{
    public class AdminEstacionamiento
    {
        private readonly List<Vehiculo> _vehiculos = new();
        private int _siguienteId = 1;

        public int GenerarId() => _siguienteId++;

        public void Agregar(Vehiculo v) => _vehiculos.Add(v);

        public void Listar()
        {
            if (_vehiculos.Count == 0)
            {
                System.Console.WriteLine("No hay vehículos.");
                return;
            }

            foreach (var v in _vehiculos)
                System.Console.WriteLine(v);
        }

        public decimal TotalDiario()
        {
            decimal total = 0;
            foreach (var v in _vehiculos)
                total += v.ObtenerTarifaDiaria();
            return total;
        }
    }
}