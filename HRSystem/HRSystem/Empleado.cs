using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRSystem
{
    // Clase base abstracta que representa un empleado genérico
    public abstract class Empleado
    {
        // Propiedad automática: nombre del empleado
        public string Nombre { get; set; }

        // Campo privado para el salario base
        private double salarioBase;

        // Propiedad con validación para evitar números negativos
        public double SalarioBase
        {
            get { return salarioBase; }
            set
            {
                if (value < 0)
                    salarioBase = 0.0; // Si es negativo, lo ponemos a 0
                else
                    salarioBase = value;
            }
        }

        // Constructor para inicializar los datos
        public Empleado(string nombre, double salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase;
        }

        // Método que las clases hijas deben implementar (abstracto)
        public abstract double CalcularNomina();

        // Método para mostrar los datos
        public override string ToString()
        {
            return $"Empleado: {Nombre}\nSalario base: {SalarioBase:C2}";
        }
    }
} 
