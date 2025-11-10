using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>();
            int opcion;

            do
            {
                Console.WriteLine("\n=== Sistema de Gestión de Personal - TechSolutions S.L ===");
                Console.WriteLine("1. Contratar Empleado");
                Console.WriteLine("2. Ver Nóminas");
                Console.WriteLine("3. Calcular Coste Total");
                Console.WriteLine("4. Salir");
                Console.Write("Elige una opción: ");

                if (!int.TryParse(Console.ReadLine(), out opcion)) opcion = 0;

                switch (opcion)
                {
                    case 1:
                        ContratarEmpleado(empleados);
                        break;
                    case 2:
                        VerNominas(empleados);
                        break;
                    case 3:
                        CalcularCosteTotal(empleados);
                        break;
                    case 4:
                        Console.WriteLine("Saliendo del sistema...");
                        break;
                    default:
                        Console.WriteLine("Opción no válida.");
                        break;
                }

            } while (opcion != 4);
        }

        static void ContratarEmpleado(List<Empleado> empleados)
        {
            Console.WriteLine("\nSeleccione tipo de empleado:");
            Console.WriteLine("1. Base");
            Console.WriteLine("2. Fijo");
            Console.WriteLine("3. Por Hora");
            Console.Write("Opción: ");
            int tipo = int.Parse(Console.ReadLine());

            Console.Write("Nombre: ");
            string nombre = Console.ReadLine();

            Console.Write("Salario base: ");
            double salario = double.Parse(Console.ReadLine());

            switch (tipo)
            {
                case 1:
                    empleados.Add(new EmpleadoBase(nombre, salario));
                    break;
                case 2:
                    Console.Write("Bono anual: ");
                    double bono = double.Parse(Console.ReadLine());
                    empleados.Add(new EmpleadoFijo(nombre, salario, bono));
                    break;
                case 3:
                    Console.Write("Tarifa por hora: ");
                    double tarifa = double.Parse(Console.ReadLine());
                    Console.Write("Horas trabajadas: ");
                    double horas = double.Parse(Console.ReadLine());
                    empleados.Add(new EmpleadoPorHora(nombre, salario, tarifa, horas));
                    break;
            }

            Console.WriteLine("Empleado añadido correctamente.");
        }

        static void VerNominas(List<Empleado> empleados)
        {
            if (empleados.Count == 0)
            {
                Console.WriteLine("No hay empleados aún.");
                return;
            }

            Console.WriteLine("\n--- Nóminas ---");
            foreach (Empleado emp in empleados)
            {
                Console.WriteLine(emp.ToString());
                Console.WriteLine($"Nómina mensual: {emp.CalcularNomina():C2}\n");
            }
        }

        static void CalcularCosteTotal(List<Empleado> empleados)
        {
            double total = 0;
            foreach (Empleado emp in empleados)
            {
                total += emp.CalcularNomina();
            }

            Console.WriteLine($"\nCoste total de nóminas: {total:C2}");
        }
    }
}
