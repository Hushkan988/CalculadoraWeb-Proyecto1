using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using calculadoraWeb.Operaciones; // Clases de operaciones (Suma, Resta, Factorial, etc

namespace calculadoraWeb
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // No se necesita inicializar nada al cargar la pagina.
        }

        /// Relaciona cada CheckBox con la clase (IOperacion) que sabe resolverlo.
        /// Agregar una operacion nueva = crear su clase en /Operaciones y una linea aqui
        
        private Dictionary<CheckBox, IOperacion> ObtenerOperacionesSeleccionables()
        {
            return new Dictionary<CheckBox, IOperacion>
            {
                { csuma, new Suma() },
                { cresta, new Resta() },
                { cmultiplicacion, new Multiplicacion() },
                { cdivision, new Division() },
                { cpotencia2, new Potencia2() },  // usa solo Numero 1
                { cpotencia3, new Potencia3() },  // usa solo Numero 1
                { craiz, new RaizCuadrada() },    // usa solo Numero 1
                { cfactorial, new Factorial() },  // usa solo Numero 1
                { cfibonacci, new Fibonacci() },  // usa solo Numero 1
            };
        }
        
        // Evento del botón "Calcular". Solo se encarga de:
        // Validar la entrada del usuario.
        // Preguntarle a cada operación marcada su resultado.
        // Mostrar todo junto en pantalla.
        // El CÓMO se calcula cada operación vive en su propia clase, no aquí.
        
        protected void boton_Click(object sender, EventArgs e)
        {
            double numero1;
            double numero2;

            // Validacion 1: Número 1 siempre es obligatorio y debe ser numerico
            if (!double.TryParse(tnumero1.Text, out numero1))
            {
                lresultado.Text = "Número 1 no es válido";
                return;
            }

            var operaciones = ObtenerOperacionesSeleccionables();

            // Validacion 2: debe haber al menos un checkbox marcado
            bool algunaSeleccionada = operaciones.Keys.Any(cb => cb.Checked);

            if (!algunaSeleccionada)
            {
                lresultado.Text = "Elige al menos una operación";
                return;
            }
            // Validación 3: Numero 2 solo es obligatorio para operaciones binarias
            // Potencia, Raiz, Factorial y Fibonacci son unarias: usan solo Número 1
            // Número 2 solo hace falta para suma, resta, multiplicación y division

            bool necesitaNumero2 = csuma.Checked || cresta.Checked || cmultiplicacion.Checked || cdivision.Checked;

            if (necesitaNumero2 && !double.TryParse(tnumero2.Text, out numero2))
            {
                lresultado.Text = "Número 2 no es válido";
                return;
            }
            // Si Numero 2 no se necesita y viene vacio esto simplemente lo deja en 0
          
            double.TryParse(tnumero2.Text, out numero2); // 0 si viene vacío y no se necesita

            List<string> resultados = new List<string>();

            // Ejecuta cada operación marcada
            foreach (var par in operaciones)
            {
                CheckBox casilla = par.Key;
                IOperacion operacion = par.Value;

                if (!casilla.Checked)
                {
                    continue;  // esta operación no fue seleccionada, se ignora
                }

                try
                {
                    // Cada clase de operacion valida sus propias reglas
                    // ej. no dividir entre cero, no factorial de negativos, etc.
                    // y lanza una excepción si algo no es valido.

                    double resultado = operacion.Calcular(numero1, numero2);
                    resultados.Add(operacion.Nombre + ": " + resultado);
                }
                catch (Exception ex)
                {
                    // Si una operación falla (raiz de negativo) se muestra
                    // su error puntual sin afectar las demas operaciones marcadas.

                    resultados.Add(operacion.Nombre + ": " + ex.Message);
                }
            }
            // Muestra todos los resultados juntos, separados por " | "
            lresultado.Text = string.Join(" | ", resultados);
        }

        // Evento del boton "Limpiar". Resetea el formulario a su estado inicial:
        // campos vacios, checkboxes desmarcados y pantalla en "0".
        
        protected void botonLimpiar_Click(object sender, EventArgs e)
        {
            tnumero1.Text = string.Empty;
            tnumero2.Text = string.Empty;
            lresultado.Text = "0";

            foreach (var casilla in ObtenerOperacionesSeleccionables().Keys)
            {
                casilla.Checked = false;
            }
        }
    }
}
