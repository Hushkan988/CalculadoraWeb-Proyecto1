namespace calculadoraWeb.Operaciones
{
    /// <summary>
    /// Contrato que debe cumplir cualquier operación de la calculadora.
    /// Cada operación se implementa en su propia clase (una responsabilidad por clase).
    /// </summary>
    public interface IOperacion
    {
        /// <summary>
        /// Nombre que se muestra en el resultado (ej. "Suma", "Factorial").
        /// </summary>
        string Nombre { get; }

        /// <summary>
        /// Ejecuta la operación. Las operaciones de un solo número (potencia, raíz,
        /// factorial, fibonacci) simplemente ignoran num2.
        /// Lanza ArgumentException / DivideByZeroException si la entrada no es válida.
        /// </summary>
        double Calcular(double num1, double num2);
    }
}
