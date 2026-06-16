namespace ProyectoPractica
{
    partial class FormMenu
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnEditor = new Button();
            btnPaint = new Button();
            btnCalculadora = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 33);
            label1.Name = "label1";
            label1.Size = new Size(124, 20);
            label1.TabIndex = 0;
            label1.Text = "MENU PRINCIPAL";
            label1.Click += label1_Click;
            // 
            // btnEditor
            // 
            btnEditor.Font = new Font("Segoe UI", 9F);
            btnEditor.Location = new Point(104, 79);
            btnEditor.Name = "btnEditor";
            btnEditor.Size = new Size(134, 29);
            btnEditor.TabIndex = 1;
            btnEditor.Text = "Editor de Texto";
            btnEditor.UseVisualStyleBackColor = true;
            btnEditor.Click += btnEditor_Click;
            // 
            // btnPaint
            // 
            btnPaint.Location = new Point(104, 125);
            btnPaint.Name = "btnPaint";
            btnPaint.Size = new Size(134, 29);
            btnPaint.TabIndex = 2;
            btnPaint.Text = "Paint";
            btnPaint.UseVisualStyleBackColor = true;
            btnPaint.Click += btnPaint_Click;
            // 
            // btnCalculadora
            // 
            btnCalculadora.Location = new Point(104, 173);
            btnCalculadora.Name = "btnCalculadora";
            btnCalculadora.Size = new Size(134, 29);
            btnCalculadora.TabIndex = 3;
            btnCalculadora.Text = "Calculadora";
            btnCalculadora.UseVisualStyleBackColor = true;
            btnCalculadora.Click += btnCalculadora_Click;
            // 
            // FormMenu
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnCalculadora);
            Controls.Add(btnPaint);
            Controls.Add(btnEditor);
            Controls.Add(label1);
            Name = "FormMenu";
            Text = "Menú Principal";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnEditor;
        private Button btnPaint;
        private Button btnCalculadora;
    }
}
