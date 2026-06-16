using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoPractica
{
    public partial class FormCalculadora : Form
    {
        double numero1;
        string operacion;

        public FormCalculadora()
        {
            InitializeComponent();
        }

        private void btn8_Click(object sender, EventArgs e)
        {

        }

        private void btn7_Click(object sender, EventArgs e)
        {

        }

        private void btn9_Click(object sender, EventArgs e)
        {

        }

        private void Numero_Click(object sender, EventArgs e)
        {
            Button boton = (Button)sender;
            txtPantalla.Text += boton.Text;
        }

        private void btn4_Click(object sender, EventArgs e)
        {

        }

        private void btn5_Click(object sender, EventArgs e)
        {

        }

        private void btn6_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {

        }

        private void btn2_Click(object sender, EventArgs e)
        {

        }

        private void btn3_Click(object sender, EventArgs e)
        {

        }

        private void btnSuma_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtPantalla.Text);
            operacion = "+";
            txtPantalla.Clear();
        }

        private void btnResta_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtPantalla.Text);
            operacion = "-";
            txtPantalla.Clear();
        }

        private void btnMultiplicacion_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtPantalla.Text);
            operacion = "*";
            txtPantalla.Clear();
        }

        private void btnDivision_Click(object sender, EventArgs e)
        {
            numero1 = Convert.ToDouble(txtPantalla.Text);
            operacion = "/";
            txtPantalla.Clear();

        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            double numero2 = Convert.ToDouble(txtPantalla.Text);
            double resultado = 0;

            switch (operacion)
            {
                case "+":
                    resultado = numero1 + numero2;
                    break;

                case "-":
                    resultado = numero1 - numero2;
                    break;

                case "*":
                    resultado = numero1 * numero2;
                    break;

                case "/":
                    resultado = numero1 / numero2;
                    break;
            }

            txtPantalla.Text = resultado.ToString();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtPantalla.Clear();
        }
    }
}
