using System;

namespace calculadoraWeb.Operaciones
{
    public class Division : IOperacion
    {
        public string Nombre => "División";

        public double Calcular(double num1, double num2)
        {
            if (num2 == 0)
            {
                throw new DivideByZeroException("No se puede dividir entre cero");
            }

            return num1 / num2;
        }
    }
}
