using System;

namespace calculadoraWeb.Operaciones
{
    
    // Eleva Numero 1 al cuadrado Ignora num2 (usa un solo operando)
    
    public class Potencia2 : IOperacion
    {
        public string Nombre => "Potencia²";

        public double Calcular(double num1, double num2)
        {
            return Math.Pow(num1, 2);
        }
    }
}
