namespace calculadoraWeb.Operaciones
{
    public class Resta : IOperacion
    {
        public string Nombre => "Resta";

        public double Calcular(double num1, double num2)
        {
            return num1 - num2;
        }
    }
}
