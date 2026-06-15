namespace GeneradorQR
{
    partial class Form1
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
            P_box = new PictureBox();
            T_texto = new TextBox();
            b_generar = new Button();
            b_guardar = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)P_box).BeginInit();
            SuspendLayout();
            // 
            // P_box
            // 
            P_box.Location = new Point(70, 28);
            P_box.Name = "P_box";
            P_box.Size = new Size(193, 200);
            P_box.TabIndex = 0;
            P_box.TabStop = false;
            // 
            // T_texto
            // 
            T_texto.Location = new Point(70, 269);
            T_texto.Name = "T_texto";
            T_texto.Size = new Size(193, 23);
            T_texto.TabIndex = 1;
            // 
            // b_generar
            // 
            b_generar.Location = new Point(70, 311);
            b_generar.Name = "b_generar";
            b_generar.Size = new Size(75, 23);
            b_generar.TabIndex = 2;
            b_generar.Text = "Generar";
            b_generar.UseVisualStyleBackColor = true;
            b_generar.Click += b_generar_Click;
            // 
            // b_guardar
            // 
            b_guardar.Location = new Point(188, 311);
            b_guardar.Name = "b_guardar";
            b_guardar.Size = new Size(75, 23);
            b_guardar.TabIndex = 3;
            b_guardar.Text = "Guardar";
            b_guardar.UseVisualStyleBackColor = true;
            b_guardar.Click += b_guardar_Click_1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(70, 251);
            label1.Name = "label1";
            label1.Size = new Size(61, 15);
            label1.TabIndex = 4;
            label1.Text = "URL/Texto";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(340, 450);
            Controls.Add(label1);
            Controls.Add(b_guardar);
            Controls.Add(b_generar);
            Controls.Add(T_texto);
            Controls.Add(P_box);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)P_box).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox P_box;
        private TextBox T_texto;
        private Button b_generar;
        private Button b_guardar;
        private Label label1;
    }
}
