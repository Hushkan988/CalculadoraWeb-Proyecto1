namespace calculadoraWeb.Operaciones
{
    public class Suma : IOperacion
    {
        public string Nombre => "Suma";

        public double Calcular(double num1, double num2)
        {
            return num1 + num2;
        }
    }
}
