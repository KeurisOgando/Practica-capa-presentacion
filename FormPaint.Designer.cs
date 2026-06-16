namespace ProyectoPractica
{
    partial class FormPaint
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelDibujo = new Panel();
            btnAmarillo = new Button();
            btnVerde = new Button();
            btnAzul = new Button();
            btnRojo = new Button();
            SuspendLayout();
            // 
            // panelDibujo
            // 
            panelDibujo.Location = new Point(176, 83);
            panelDibujo.Name = "panelDibujo";
            panelDibujo.Size = new Size(400, 154);
            panelDibujo.TabIndex = 0;
            panelDibujo.Paint += panelDibujo_Paint;
            // 
            // btnAmarillo
            // 
            btnAmarillo.Location = new Point(476, 48);
            btnAmarillo.Name = "btnAmarillo";
            btnAmarillo.Size = new Size(94, 29);
            btnAmarillo.TabIndex = 3;
            btnAmarillo.Text = "Amarillo";
            btnAmarillo.UseVisualStyleBackColor = true;
            btnAmarillo.Click += btnAmarillo_Click;
            // 
            // btnVerde
            // 
            btnVerde.Location = new Point(376, 48);
            btnVerde.Name = "btnVerde";
            btnVerde.Size = new Size(94, 29);
            btnVerde.TabIndex = 2;
            btnVerde.Text = "Verde";
            btnVerde.UseVisualStyleBackColor = true;
            btnVerde.Click += btnVerde_Click;
            // 
            // btnAzul
            // 
            btnAzul.Location = new Point(276, 48);
            btnAzul.Name = "btnAzul";
            btnAzul.Size = new Size(94, 29);
            btnAzul.TabIndex = 1;
            btnAzul.Text = "Azul";
            btnAzul.UseVisualStyleBackColor = true;
            btnAzul.Click += btnAzul_Click;
            // 
            // btnRojo
            // 
            btnRojo.Location = new Point(176, 48);
            btnRojo.Name = "btnRojo";
            btnRojo.Size = new Size(94, 29);
            btnRojo.TabIndex = 0;
            btnRojo.Text = "Rojo";
            btnRojo.UseVisualStyleBackColor = true;
            btnRojo.Click += btnRojo_Click;
            // 
            // FormPaint
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnAmarillo);
            Controls.Add(panelDibujo);
            Controls.Add(btnVerde);
            Controls.Add(btnRojo);
            Controls.Add(btnAzul);
            Name = "FormPaint";
            Text = "FormPaint";
            ResumeLayout(false);
        }

        #endregion

        private Panel panelDibujo;
        private Button btnAmarillo;
        private Button btnVerde;
        private Button btnAzul;
        private Button btnRojo;
    }
}