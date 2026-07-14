using System;

namespace calculadoraWeb.Operaciones
{
    // Devuelve el n-ésimo número de Fibonacci, usando Número 1 como n
    // Ignora num2 (usa un solo operando). Requiere un entero no negativo
   
    public class Fibonacci : IOperacion
    {
        // Mas alla de esto un double ya no puede representar el resultado con precision
        private const int LimiteMaximo = 1476;

        public string Nombre => "Fibonacci";

        public double Calcular(double num1, double num2)
        {
            if (num1 < 0 || num1 != Math.Floor(num1))
            {
                throw new ArgumentException("Fibonacci requiere un número entero no negativo");
            }

            if (num1 > LimiteMaximo)
            {
                throw new ArgumentException("El número es demasiado grande para calcular su Fibonacci");
            }

            int n = (int)num1;
            double anterior = 0;
            double actual = 1;

            for (int i = 0; i < n; i++)
            {
                double siguiente = anterior + actual;
                anterior = actual;
                actual = siguiente;
            }

            return anterior;
        }
    }
}
