namespace ProyectoPractica
{
    public partial class FormMenu : Form
    {
        public FormMenu()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void btnCalculadora_Click(object sender, EventArgs e)
        {
            FormCalculadora calculadora = new FormCalculadora();
            calculadora.Show();
        }

        private void btnPaint_Click(object sender, EventArgs e)
        {
            FormPaint paint = new FormPaint();
            paint.Show();
        }

        private void btnEditor_Click(object sender, EventArgs e)
        {
            FormEditor editor = new FormEditor();
            editor.Show();
        }
    }
}
