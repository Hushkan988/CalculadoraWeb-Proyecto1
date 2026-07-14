using System;

namespace calculadoraWeb.Operaciones
{
    
    // Raiz cuadrada de Numero 1 Ignora num2 (usa un solo operando)
    
    public class RaizCuadrada : IOperacion
    {
        public string Nombre => "Raíz cuadrada";

        public double Calcular(double num1, double num2)
        {
            if (num1 < 0)
            {
                throw new ArgumentException("No existe raíz cuadrada real de un número negativo");
            }

            return Math.Sqrt(num1);
        }
    }
}
