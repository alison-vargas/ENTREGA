using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnCalcular_Click(object sender, EventArgs e)
        {
            double peso, altura;

            // Validar entradas
            if (!double.TryParse(txtPeso.Text, out peso))
            {
                MessageBox.Show("Ingrese un número válido en el peso.");
                return;
            }

            if (!double.TryParse(txtAltura.Text, out altura))
            {
                MessageBox.Show("Ingrese un número válido en la altura.");
                return;
            }

            if (altura <= 0)
            {
                MessageBox.Show("La altura debe ser mayor que cero.");
                return;
            }

            // Calcular IMC
            double imc = peso / (altura * altura);

            // Determinar categoría
            string categoria;
            if (imc < 18.5)
                categoria = "Bajo peso";
            else if (imc < 25)
                categoria = "Normal";
            else if (imc < 30)
                categoria = "Sobrepeso";
            else
                categoria = "Obesidad";

            // Mostrar resultado
            lblResultado.Text = "IMC: " + imc.ToString("F2") + " - " + categoria;

        }
    }
}
