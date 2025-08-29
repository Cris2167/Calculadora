using System;
using System.Windows.Forms;

namespace calculadora
{
    public partial class Form1 : Form
    {
        private double valorActual = 0;
        private double valorAnterior = 0;
        private double memoria = 0;
        private string operador = "";
        private bool nuevoNumero = true;
        private bool puntoDecimal = false;

        public Form1()
        {
            InitializeComponent();
            // Configurar textbox como solo lectura
            textBox1.ReadOnly = true;
            textBox1.Text = "0";
        }

        private void btnNumero_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string numero = boton.Text;

            if (nuevoNumero)
            {
                textBox1.Text = numero;
                nuevoNumero = false;
                puntoDecimal = false;
            }
            else
            {
                // Limitar la longitud máxima
                if (textBox1.Text.Length < 15)
                {
                    // Evitar múltiples ceros a la izquierda
                    if (textBox1.Text == "0" && numero != ".")
                    {
                        textBox1.Text = numero;
                    }
                    else
                    {
                        textBox1.Text += numero;
                    }
                }
            }

            // Convertir a número
            if (double.TryParse(textBox1.Text, out double resultado))
            {
                valorActual = resultado;
            }
        }

        private void btnOperador_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            string nuevoOperador = boton.Text;

            if (!nuevoNumero)
            {
                // Si ya hay un número ingresado, calcular primero
                Calcular();
                operador = nuevoOperador;
                valorAnterior = valorActual;
                nuevoNumero = true;
                puntoDecimal = false;
            }
            else if (valorAnterior != 0)
            {
                // Permitir cambiar el operador
                operador = nuevoOperador;
            }
        }

        private void Calcular()
        {
            if (string.IsNullOrEmpty(operador)) return;

            try
            {
                switch (operador)
                {
                    case "+":
                        valorActual = valorAnterior + valorActual;
                        break;
                    case "-":
                        valorActual = valorAnterior - valorActual;
                        break;
                    case "x":
                        valorActual = valorAnterior * valorActual;
                        break;
                    case "/":
                        if (valorActual == 0)
                            throw new DivideByZeroException();
                        valorActual = valorAnterior / valorActual;
                        break;
                    case "%":
                        valorActual = (valorAnterior * valorActual) / 100;
                        break;

                    case "^":
                        valorActual = Math.Pow(valorAnterior, valorActual);
                        break;
                }

                textBox1.Text = valorActual.ToString();
                valorAnterior = valorActual;
            }
            catch (DivideByZeroException)
            {
                MessageBox.Show("No se puede dividir por cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnC_Click(null, null);
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(operador) && !nuevoNumero)
            {
                Calcular();
                operador = "";
                nuevoNumero = true;
                puntoDecimal = textBox1.Text.Contains(".");
            }
        }

        private void btnPunto_Click(object sender, EventArgs e)
        {
            if (nuevoNumero)
            {
                textBox1.Text = "0.";
                nuevoNumero = false;
                puntoDecimal = true;
            }
            else if (!puntoDecimal)
            {
                textBox1.Text += ".";
                puntoDecimal = true;
            }
        }

        private void btnCE_Click(object sender, EventArgs e)
        {
            // Limpiar entrada actual
            textBox1.Text = "0";
            valorActual = 0;
            puntoDecimal = false;
            nuevoNumero = true;
        }

        private void btnC_Click(object sender, EventArgs e)
        {
            // Limpiar todo
            textBox1.Text = "0";
            valorActual = 0;
            valorAnterior = 0;
            operador = "";
            nuevoNumero = true;
            puntoDecimal = false;
        }

        private void btnMasMenos_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double valor))
            {
                valorActual = -valor;
                textBox1.Text = valorActual.ToString();
            }
        }

        // Funciones de memoria
        private void btnMC_Click(object sender, EventArgs e)
        {
            memoria = 0;
        }

        private void btnMR_Click(object sender, EventArgs e)
        {
            textBox1.Text = memoria.ToString();
            valorActual = memoria;
            nuevoNumero = true;
            puntoDecimal = memoria.ToString().Contains(".");
        }

        private void btnMMenos_Click(object sender, EventArgs e)
        {
            memoria -= valorActual;
        }

        private void btnMMas_Click(object sender, EventArgs e)
        {
            memoria += valorActual;
        }

        // Funciones científicas
        private void btnLog_Click(object sender, EventArgs e)
        {
            if (valorActual > 0)
            {
                valorActual = Math.Log10(valorActual);
                textBox1.Text = valorActual.ToString();
                nuevoNumero = true;
                puntoDecimal = textBox1.Text.Contains(".");
            }
            else
            {
                MessageBox.Show("No se puede calcular el logaritmo de un número negativo o cero", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPi_Click(object sender, EventArgs e)
        {
            valorActual = Math.PI;
            textBox1.Text = valorActual.ToString();

            // Permite que π se use como número en operaciones (ej: 2 × π)
            nuevoNumero = false;
            puntoDecimal = true;
        }

        private void btnRaiz_Click(object sender, EventArgs e)
        {
            if (valorActual >= 0)
            {
                valorActual = Math.Sqrt(valorActual);
                textBox1.Text = valorActual.ToString();
                nuevoNumero = true;
                puntoDecimal = textBox1.Text.Contains(".");
            }
            else
            {
                MessageBox.Show("No se puede calcular la raíz de un número negativo", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnPotencia_Click(object sender, EventArgs e)
        {
            operador = "^";
            valorAnterior = valorActual;
            nuevoNumero = true;
            puntoDecimal = false;
        }

        private void btnPorcentaje_Click(object sender, EventArgs e)
        {
            if (valorAnterior != 0)
            {
                valorActual = valorAnterior * (valorActual / 100);
                textBox1.Text = valorActual.ToString();
                nuevoNumero = true;
            }
        }
    }
}