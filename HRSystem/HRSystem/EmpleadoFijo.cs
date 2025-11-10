using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
    // Clase que representa a un empleado fijo
    public class EmpleadoFijo : Empleado
    {
        private double bonoAnual;

        public double BonoAnual
        {
            get { return bonoAnual; }
            set
            {
                if (value < 0)
                    bonoAnual = 0.0;
                else
                    bonoAnual = value;
            }
        }

        // Constructor que usa el de la clase base
        public EmpleadoFijo(string nombre, double salarioBase, double bonoAnual)
            : base(nombre, salarioBase)
        {
            BonoAnual = bonoAnual;
        }

        // Método que calcula la nómina
        public override double CalcularNomina()
        {
            return SalarioBase + (BonoAnual / 12);
        }

        // Muestra la información del empleado
        public override string ToString()
        {
            return $"{base.ToString()}\nTipo: Empleado Fijo\nBono anual: {BonoAnual:C2}";
        }
    }
}
