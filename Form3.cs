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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private bool ValidarEntradas(out double n1, out double n2)
        {
            errorProvider1.SetError(txtNumero1, "");
            errorProvider1.SetError(txtNumero2, "");
            n1 = n2 = 0;

            bool valido = true;

            if (!double.TryParse(txtNumero1.Text, out n1))
            {
                errorProvider1.SetError(txtNumero1, "Introduce un número válido.");
                valido = false;
            }
            if (!double.TryParse(txtNumero2.Text, out n2))
            {
                errorProvider1.SetError(txtNumero2, "Introduce un número válido.");
                valido = false;
            }
            return valido;
        }

        private void btnSumar_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double n1, out double n2))
                lblResultado.Text = $"{n1} + {n2} = {n1 + n2}";
            else
                lblResultado.Text = "";
        }

        private void btnRestar_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double n1, out double n2))
                lblResultado.Text = $"{n1} - {n2} = {n1 - n2}";
            else
                lblResultado.Text = "";
        }

        private void btnMultiplicar_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double n1, out double n2))
                lblResultado.Text = $"{n1} × {n2} = {n1 * n2}";
            else
                lblResultado.Text = "";
        }

        private void btnDividir_Click(object sender, EventArgs e)
        {
            if (ValidarEntradas(out double n1, out double n2))
            {
                if (n2 == 0)
                {
                    errorProvider1.SetError(txtNumero2, "No se puede dividir entre cero.");
                    lblResultado.Text = "";
                }
                else
                {
                    lblResultado.Text = $"{n1} ÷ {n2} = {n1 / n2}";
                }
            }
            else
            {
                lblResultado.Text = "";
            }
        }

        private void txtNumero1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
