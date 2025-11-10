using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
    // Clase para empleados con salario fijo simple
    public class EmpleadoBase : Empleado
    {
        public EmpleadoBase(string nombre, double salarioBase)
            : base(nombre, salarioBase)
        {
        }

        public override double CalcularNomina()
        {
            return SalarioBase;
        }

        public override string ToString()
        {
            return $"{base.ToString()}\nTipo: Empleado Base";
        }
    }
}

