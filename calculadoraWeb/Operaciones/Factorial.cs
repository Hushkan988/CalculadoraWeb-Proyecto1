using System;

namespace calculadoraWeb.Operaciones
{
    
    // Factorial de Numero 1. Ignora num2 usa un solo operando
    // Requiere un entero no negativo
   
    public class Factorial : IOperacion
    {
        // 170! es el límite antes de desbordar un double
        private const int LimiteMaximo = 170;

        public string Nombre => "Factorial";

        public double Calcular(double num1, double num2)
        {
            if (num1 < 0 || num1 != Math.Floor(num1))
            {
                throw new ArgumentException("El factorial requiere un número entero no negativo");
            }

            if (num1 > LimiteMaximo)
            {
                throw new ArgumentException("El número es demasiado grande para calcular su factorial");
            }

            int n = (int)num1;
            double resultado = 1;

            for (int i = 2; i <= n; i++)
            {
                resultado *= i;
            }

            return resultado;
        }
    }
}
