using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
    // Clase para empleados que cobran por hora
    public class EmpleadoPorHora : Empleado
    {
        private double tarifaHora;
        private double horasTrabajadasMes;

        public double TarifaHora
        {
            get { return tarifaHora; }
            set
            {
                if (value < 0)
                    tarifaHora = 0.0;
                else
                    tarifaHora = value;
            }
        }

        public double HorasTrabajadasMes
        {
            get { return horasTrabajadasMes; }
            set
            {
                if (value < 0)
                    horasTrabajadasMes = 0.0;
                else
                    horasTrabajadasMes = value;
            }
        }

        // Constructor que usa el de la clase base
        public EmpleadoPorHora(string nombre, double salarioBase, double tarifaHora, double horasTrabajadasMes)
            : base(nombre, salarioBase)
        {
            TarifaHora = tarifaHora;
            HorasTrabajadasMes = horasTrabajadasMes;
        }

        // Calculamos la nómina mensual
        public override double CalcularNomina()
        {
            return SalarioBase + (TarifaHora * HorasTrabajadasMes);
        }

        // Mostramos los datos
        public override string ToString()
        {
            return $"{base.ToString()}\nTipo: Empleado por Hora\nTarifa por hora: {TarifaHora:C2}\nHoras trabajadas: {HorasTrabajadasMes}";
        }
    }
}
