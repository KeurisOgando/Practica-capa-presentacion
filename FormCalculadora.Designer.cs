namespace ProyectoPractica
{
    partial class FormCalculadora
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
            txtPantalla = new TextBox();
            btn7 = new Button();
            btn8 = new Button();
            btn9 = new Button();
            btnDivision = new Button();
            btn4 = new Button();
            btn5 = new Button();
            btn6 = new Button();
            btnMultiplicacion = new Button();
            btn1 = new Button();
            btn2 = new Button();
            btn3 = new Button();
            btnResta = new Button();
            btn0 = new Button();
            btnLimpiar = new Button();
            btnIgual = new Button();
            btnSuma = new Button();
            SuspendLayout();
            // 
            // txtPantalla
            // 
            txtPantalla.Location = new Point(97, 41);
            txtPantalla.Name = "txtPantalla";
            txtPantalla.Size = new Size(394, 27);
            txtPantalla.TabIndex = 0;
            // 
            // btn7
            // 
            btn7.Location = new Point(97, 86);
            btn7.Name = "btn7";
            btn7.Size = new Size(94, 29);
            btn7.TabIndex = 1;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += Numero_Click;
            // 
            // btn8
            // 
            btn8.Location = new Point(197, 86);
            btn8.Name = "btn8";
            btn8.Size = new Size(94, 29);
            btn8.TabIndex = 2;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += Numero_Click;
            // 
            // btn9
            // 
            btn9.Location = new Point(297, 86);
            btn9.Name = "btn9";
            btn9.Size = new Size(94, 29);
            btn9.TabIndex = 3;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += Numero_Click;
            // 
            // btnDivision
            // 
            btnDivision.Location = new Point(397, 86);
            btnDivision.Name = "btnDivision";
            btnDivision.Size = new Size(94, 29);
            btnDivision.TabIndex = 4;
            btnDivision.Text = "/";
            btnDivision.UseVisualStyleBackColor = true;
            btnDivision.Click += btnDivision_Click;
            // 
            // btn4
            // 
            btn4.Location = new Point(97, 131);
            btn4.Name = "btn4";
            btn4.Size = new Size(94, 29);
            btn4.TabIndex = 5;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += Numero_Click;
            // 
            // btn5
            // 
            btn5.Location = new Point(197, 131);
            btn5.Name = "btn5";
            btn5.Size = new Size(94, 29);
            btn5.TabIndex = 6;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += Numero_Click;
            // 
            // btn6
            // 
            btn6.Location = new Point(297, 131);
            btn6.Name = "btn6";
            btn6.Size = new Size(94, 29);
            btn6.TabIndex = 7;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += Numero_Click;
            // 
            // btnMultiplicacion
            // 
            btnMultiplicacion.Location = new Point(397, 131);
            btnMultiplicacion.Name = "btnMultiplicacion";
            btnMultiplicacion.Size = new Size(94, 29);
            btnMultiplicacion.TabIndex = 8;
            btnMultiplicacion.Text = "*";
            btnMultiplicacion.UseVisualStyleBackColor = true;
            btnMultiplicacion.Click += btnMultiplicacion_Click;
            // 
            // btn1
            // 
            btn1.Location = new Point(97, 182);
            btn1.Name = "btn1";
            btn1.Size = new Size(94, 29);
            btn1.TabIndex = 9;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += Numero_Click;
            // 
            // btn2
            // 
            btn2.Location = new Point(197, 182);
            btn2.Name = "btn2";
            btn2.Size = new Size(94, 29);
            btn2.TabIndex = 10;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += Numero_Click;
            // 
            // btn3
            // 
            btn3.Location = new Point(297, 182);
            btn3.Name = "btn3";
            btn3.Size = new Size(94, 29);
            btn3.TabIndex = 11;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += Numero_Click;
            // 
            // btnResta
            // 
            btnResta.Location = new Point(397, 182);
            btnResta.Name = "btnResta";
            btnResta.Size = new Size(94, 29);
            btnResta.TabIndex = 12;
            btnResta.Text = "-";
            btnResta.UseVisualStyleBackColor = true;
            btnResta.Click += btnResta_Click;
            // 
            // btn0
            // 
            btn0.Location = new Point(97, 233);
            btn0.Name = "btn0";
            btn0.Size = new Size(94, 29);
            btn0.TabIndex = 13;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += Numero_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(197, 233);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 14;
            btnLimpiar.Text = "C";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // btnIgual
            // 
            btnIgual.Location = new Point(297, 233);
            btnIgual.Name = "btnIgual";
            btnIgual.Size = new Size(94, 29);
            btnIgual.TabIndex = 15;
            btnIgual.Text = "=";
            btnIgual.UseVisualStyleBackColor = true;
            btnIgual.Click += btnIgual_Click;
            // 
            // btnSuma
            // 
            btnSuma.Location = new Point(397, 233);
            btnSuma.Name = "btnSuma";
            btnSuma.Size = new Size(94, 29);
            btnSuma.TabIndex = 16;
            btnSuma.Text = "+";
            btnSuma.UseVisualStyleBackColor = true;
            btnSuma.Click += btnSuma_Click;
            // 
            // FormCalculadora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnSuma);
            Controls.Add(btnIgual);
            Controls.Add(btnLimpiar);
            Controls.Add(btn0);
            Controls.Add(btnResta);
            Controls.Add(btn3);
            Controls.Add(btn2);
            Controls.Add(btn1);
            Controls.Add(btnMultiplicacion);
            Controls.Add(btn6);
            Controls.Add(btn5);
            Controls.Add(btn4);
            Controls.Add(btnDivision);
            Controls.Add(btn9);
            Controls.Add(btn8);
            Controls.Add(btn7);
            Controls.Add(txtPantalla);
            Name = "FormCalculadora";
            Text = "FormCalculadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPantalla;
        private Button btn7;
        private Button btn8;
        private Button btn9;
        private Button btnDivision;
        private Button btn4;
        private Button btn5;
        private Button btn6;
        private Button btnMultiplicacion;
        private Button btn1;
        private Button btn2;
        private Button btn3;
        private Button btnResta;
        private Button btn0;
        private Button btnLimpiar;
        private Button btnIgual;
        private Button btnSuma;
    }
}