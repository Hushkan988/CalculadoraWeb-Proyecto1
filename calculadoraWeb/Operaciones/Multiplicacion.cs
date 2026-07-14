namespace calculadoraWeb.Operaciones
{
    public class Multiplicacion : IOperacion
    {
        public string Nombre => "Multiplicación";

        public double Calcular(double num1, double num2)
        {
            return num1 * num2;
        }
    }
}
