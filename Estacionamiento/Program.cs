using System;

namespace Estacionamiento
{
    class Program
    {
        static void Main()
        {
            var admin = new AdminEstacionamiento();
            bool salir = false;

            while (!salir)
            {
                Console.WriteLine();
                Console.WriteLine("1) Agregar vehículo");
                Console.WriteLine("2) Listar vehículos");
                Console.WriteLine("3) Facturación diaria");
                Console.WriteLine("4) Salir");
                Console.Write("Opción: ");
                var op = Console.ReadLine();

                switch (op)
                {
                    case "1":
                        Agregar(admin);
                        break;
                    case "2":
                        admin.Listar();
                        break;
                    case "3":
                        Console.WriteLine("Total: " + admin.TotalDiario());
                        break;
                    case "4":
                        salir = true;
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
        }

        static void Agregar(AdminEstacionamiento admin)
        {
            Console.WriteLine("Tipos: 1-Auto 2-Camioneta 3-Moto 4-Bicicleta 5-Camion");
            Console.Write("Tipo: ");
            var tipo = Console.ReadLine();
            Console.Write("Dueño: ");
            var duenio = Console.ReadLine() ?? "";

            int id = admin.GenerarId();

            if (tipo == "1")
            {
                Console.Write("Puertas: ");
                int puertas = int.TryParse(Console.ReadLine(), out var p) ? p : 0;
                Console.Write("Combustible: ");
                var comb = Console.ReadLine() ?? "";
                admin.Agregar(new Auto(id, duenio, puertas, comb));
            }
            else if (tipo == "2")
            {
                Console.Write("Capacidad kg: ");
                decimal cap = decimal.TryParse(Console.ReadLine(), out var c) ? c : 0;
                Console.Write("Es 4x4 (s/n): ");
                var r = Console.ReadLine();
                bool es4x4 = r == "s" || r == "S";
                admin.Agregar(new Camioneta(id, duenio, cap, es4x4));
            }
            else if (tipo == "3")
            {
                Console.Write("Cilindrada: ");
                int cil = int.TryParse(Console.ReadLine(), out var ci) ? ci : 0;
                Console.Write("Tipo moto: ");
                var tm = Console.ReadLine() ?? "";
                admin.Agregar(new Moto(id, duenio, cil, tm));
            }
            else if (tipo == "4")
            {
                Console.Write("Tipo bici: ");
                var tb = Console.ReadLine() ?? "";
                Console.Write("Material: ");
                var mat = Console.ReadLine() ?? "";
                admin.Agregar(new Bicicleta(id, duenio, tb, mat));
            }
            else if (tipo == "5")
            {
                Console.Write("Ejes: ");
                int ejes = int.TryParse(Console.ReadLine(), out var e) ? e : 0;
                Console.Write("Peso max kg: ");
                decimal pm = decimal.TryParse(Console.ReadLine(), out var pmv) ? pmv : 0;
                admin.Agregar(new Camion(id, duenio, ejes, pm));
            }
            else
            {
                Console.WriteLine("Tipo inválido.");
            }
        }
    }
}