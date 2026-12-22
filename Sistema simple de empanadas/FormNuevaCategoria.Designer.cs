namespace Sistema_simple_de_empanadas
{
    partial class FormNuevaCategoria
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlTarjeta = new Panel();
            tlpForm = new TableLayoutPanel();
            label1 = new Label();
            txtNombreCat = new TextBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            pnlTarjeta.SuspendLayout();
            tlpForm.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTarjeta
            // 
            pnlTarjeta.BackColor = Color.White;
            pnlTarjeta.BorderStyle = BorderStyle.None;
            pnlTarjeta.Controls.Add(tlpForm);
            pnlTarjeta.Dock = DockStyle.Fill;
            pnlTarjeta.Location = new Point(12, 12);
            pnlTarjeta.Name = "pnlTarjeta";
            pnlTarjeta.Padding = new Padding(20);
            pnlTarjeta.Size = new Size(396, 196);
            pnlTarjeta.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.BackColor = Color.White;
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(label1, 0, 0);
            tlpForm.Controls.Add(txtNombreCat, 0, 1);
            tlpForm.Controls.Add(btnGuardar, 0, 2);
            tlpForm.Controls.Add(btnCancelar, 0, 3);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(20, 20);
            tlpForm.Margin = new Padding(0);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 4;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpForm.Size = new Size(356, 156);
            tlpForm.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = false;
            label1.BackColor = Color.Transparent;
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(0, 0);
            label1.Margin = new Padding(0);
            label1.Name = "label1";
            label1.Size = new Size(356, 28);
            label1.TabIndex = 0;
            label1.Text = "Nombre de la nueva categoría";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            label1.Click += label1_Click;
            // 
            // txtNombreCat
            // 
            txtNombreCat.BackColor = Color.White;
            txtNombreCat.BorderStyle = BorderStyle.FixedSingle;
            txtNombreCat.Dock = DockStyle.Fill;
            txtNombreCat.Font = new Font("Segoe UI", 10F);
            txtNombreCat.ForeColor = Color.FromArgb(15, 23, 42);
            txtNombreCat.Location = new Point(0, 32);
            txtNombreCat.Margin = new Padding(0, 4, 0, 12);
            txtNombreCat.Name = "txtNombreCat";
            txtNombreCat.PlaceholderText = "Ej. Bebidas";
            txtNombreCat.Size = new Size(356, 36);
            txtNombreCat.TabIndex = 1;
            txtNombreCat.KeyDown += txtNombreCat_KeyDown;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.FromArgb(37, 99, 235);
            btnGuardar.Cursor = Cursors.Hand;
            btnGuardar.Dock = DockStyle.Fill;
            btnGuardar.FlatAppearance.BorderSize = 0;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnGuardar.ForeColor = Color.White;
            btnGuardar.Location = new Point(0, 84);
            btnGuardar.Margin = new Padding(0, 0, 0, 8);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(356, 40);
            btnGuardar.TabIndex = 2;
            btnGuardar.Text = "Guardar Categoría";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.FromArgb(226, 232, 240);
            btnCancelar.Cursor = Cursors.Hand;
            btnCancelar.Dock = DockStyle.Fill;
            btnCancelar.FlatAppearance.BorderSize = 0;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCancelar.ForeColor = Color.FromArgb(71, 85, 105);
            btnCancelar.Location = new Point(0, 132);
            btnCancelar.Margin = new Padding(0);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(356, 34);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FormNuevaCategoria
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(420, 220);
            Controls.Add(pnlTarjeta);
            MinimumSize = new Size(360, 200);
            Name = "FormNuevaCategoria";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nueva Categoría";
            Load += FormNuevaCategoria_Load;
            pnlTarjeta.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTarjeta;
        private TableLayoutPanel tlpForm;
        private Button btnGuardar;
        private Label label1;
        private TextBox txtNombreCat;
        private Button btnCancelar;
    }
}
