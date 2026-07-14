using System;

namespace calculadoraWeb.Operaciones
{
   
    // Eleva Numero 1 al cubo Ignora num2 (usa un solo operando)
    
    public class Potencia3 : IOperacion
    {
        public string Nombre => "Potencia³";

        public double Calcular(double num1, double num2)
        {
            return Math.Pow(num1, 3);
        }
    }
}
