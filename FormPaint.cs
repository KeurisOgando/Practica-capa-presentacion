using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ProyectoPractica
{
    public partial class FormPaint : Form
    {
        public FormPaint()
        {
            InitializeComponent();
        }

        private void panelDibujo_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnRojo_Click(object sender, EventArgs e)
        {
            panelDibujo.BackColor = Color.Red;
        }

        private void btnAzul_Click(object sender, EventArgs e)
        {
            panelDibujo.BackColor = Color.Blue;
        }

        private void btnVerde_Click(object sender, EventArgs e)
        {
            panelDibujo.BackColor = Color.Green;
        }

        private void btnAmarillo_Click(object sender, EventArgs e)
        {
            panelDibujo.BackColor = Color.Yellow;
        }
    }
}
