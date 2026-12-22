namespace Sistema_simple_de_empanadas
{
    partial class FormNuevaCategoria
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
            btnGuardar = new Button();
            label1 = new Label();
            txtNombreCat = new TextBox();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Honeydew;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Location = new Point(53, 169);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(207, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(98, 86);
            label1.Name = "label1";
            label1.Size = new Size(95, 15);
            label1.TabIndex = 1;
            label1.Text = "Nueva Categoría";
            label1.Click += label1_Click;
            // 
            // txtNombreCat
            // 
            txtNombreCat.Location = new Point(53, 130);
            txtNombreCat.Name = "txtNombreCat";
            txtNombreCat.Size = new Size(206, 23);
            txtNombreCat.TabIndex = 2;
            // 
            // FormNuevaCategoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(315, 238);
            Controls.Add(txtNombreCat);
            Controls.Add(label1);
            Controls.Add(btnGuardar);
            Name = "FormNuevaCategoria";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FormNuevaCategoria";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Label label1;
        private TextBox txtNombreCat;
    }
}