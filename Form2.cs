using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsAppTarea
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
            cmbConversion.SelectedIndex = 0;
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            errorProvider1.SetError(txtTemperatura, "");
            lblResultado.Text = "";

            if (!double.TryParse(txtTemperatura.Text, out double temp))
            {
                errorProvider1.SetError(txtTemperatura, "Introduce un número válido.");
                return;
            }

            string resultado = "";
            if (cmbConversion.SelectedIndex == 0)
            {
                // Celsius a Fahrenheit
                double f = temp * 9 / 5 + 32;
                resultado = $"{temp} °C = {f:F2} °F";
            }
            else
            {
                // Fahrenheit a Celsius
                double c = (temp - 32) * 5 / 9;
                resultado = $"{temp} °F = {c:F2} °C";
            }
            lblResultado.Text = resultado;
        }
    }
}
