namespace Sistema_simple_de_empanadas
{
    partial class FormHistorial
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
            tlpPrincipal = new TableLayoutPanel();
            tlpFiltros = new TableLayoutPanel();
            lblPeriodo = new Label();
            cmbPeriodo = new ComboBox();
            dtpDesde = new DateTimePicker();
            dtpHasta = new DateTimePicker();
            btnFiltrar = new Button();
            pnlResumen = new Panel();
            lblResumen = new Label();
            tlpGrillas = new TableLayoutPanel();
            pnlVentas = new Panel();
            tlpVentasContenido = new TableLayoutPanel();
            lblTituloVentas = new Label();
            dgvVentas = new DataGridView();
            pnlDetalle = new Panel();
            tlpDetalleContenido = new TableLayoutPanel();
            lblTituloDetalle = new Label();
            lblPagoDetalle = new Label();
            dgvDetalles = new DataGridView();
            pnlBotones = new Panel();
            btnCerrar = new Button();
            tlpPrincipal.SuspendLayout();
            tlpFiltros.SuspendLayout();
            pnlResumen.SuspendLayout();
            tlpGrillas.SuspendLayout();
            pnlVentas.SuspendLayout();
            tlpVentasContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            pnlDetalle.SuspendLayout();
            tlpDetalleContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).BeginInit();
            pnlBotones.SuspendLayout();
            SuspendLayout();
            // 
            // tlpPrincipal
            // 
            tlpPrincipal.BackColor = Color.FromArgb(244, 246, 249);
            tlpPrincipal.ColumnCount = 1;
            tlpPrincipal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpPrincipal.Controls.Add(tlpFiltros, 0, 0);
            tlpPrincipal.Controls.Add(pnlResumen, 0, 1);
            tlpPrincipal.Controls.Add(tlpGrillas, 0, 2);
            tlpPrincipal.Controls.Add(pnlBotones, 0, 3);
            tlpPrincipal.Dock = DockStyle.Fill;
            tlpPrincipal.Location = new Point(12, 12);
            tlpPrincipal.Margin = new Padding(0);
            tlpPrincipal.Name = "tlpPrincipal";
            tlpPrincipal.RowCount = 4;
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpPrincipal.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            tlpPrincipal.Size = new Size(976, 536);
            tlpPrincipal.TabIndex = 0;
            // 
            // tlpFiltros
            // 
            tlpFiltros.BackColor = Color.White;
            tlpFiltros.ColumnCount = 6;
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 86F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 164F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 144F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpFiltros.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            tlpFiltros.Controls.Add(lblPeriodo, 0, 0);
            tlpFiltros.Controls.Add(cmbPeriodo, 1, 0);
            tlpFiltros.Controls.Add(dtpDesde, 2, 0);
            tlpFiltros.Controls.Add(dtpHasta, 3, 0);
            tlpFiltros.Controls.Add(btnFiltrar, 5, 0);
            tlpFiltros.Dock = DockStyle.Fill;
            tlpFiltros.Location = new Point(0, 0);
            tlpFiltros.Margin = new Padding(0, 0, 0, 10);
            tlpFiltros.Name = "tlpFiltros";
            tlpFiltros.Padding = new Padding(12, 10, 12, 10);
            tlpFiltros.RowCount = 1;
            tlpFiltros.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpFiltros.Size = new Size(976, 58);
            tlpFiltros.TabIndex = 3;
            // 
            // lblPeriodo
            // 
            lblPeriodo.AutoSize = false;
            lblPeriodo.Dock = DockStyle.Fill;
            lblPeriodo.Font = new Font("Segoe UI", 9F);
            lblPeriodo.ForeColor = Color.FromArgb(15, 23, 42);
            lblPeriodo.Location = new Point(12, 12);
            lblPeriodo.Margin = new Padding(0, 0, 8, 0);
            lblPeriodo.Name = "lblPeriodo";
            lblPeriodo.Size = new Size(78, 36);
            lblPeriodo.TabIndex = 0;
            lblPeriodo.Text = "Período:";
            lblPeriodo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbPeriodo
            // 
            cmbPeriodo.Dock = DockStyle.Fill;
            cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeriodo.FlatStyle = FlatStyle.Standard;
            cmbPeriodo.Font = new Font("Segoe UI", 9F);
            cmbPeriodo.Items.AddRange(new object[] { "Últimos 7 días", "Hoy", "Este mes", "Rango personalizado", "Todas" });
            cmbPeriodo.Location = new Point(106, 12);
            cmbPeriodo.Margin = new Padding(0, 0, 8, 0);
            cmbPeriodo.Name = "cmbPeriodo";
            cmbPeriodo.SelectedIndex = 0;
            cmbPeriodo.Size = new Size(156, 36);
            cmbPeriodo.TabIndex = 1;
            cmbPeriodo.SelectedIndexChanged += CmbPeriodo_SelectedIndexChanged;
            // 
            // dtpDesde
            // 
            dtpDesde.Dock = DockStyle.Fill;
            dtpDesde.Enabled = false;
            dtpDesde.Font = new Font("Segoe UI", 9F);
            dtpDesde.Format = DateTimePickerFormat.Short;
            dtpDesde.Location = new Point(278, 12);
            dtpDesde.Margin = new Padding(0, 0, 8, 0);
            dtpDesde.Name = "dtpDesde";
            dtpDesde.Size = new Size(136, 36);
            dtpDesde.TabIndex = 2;
            // 
            // dtpHasta
            // 
            dtpHasta.Dock = DockStyle.Fill;
            dtpHasta.Enabled = false;
            dtpHasta.Font = new Font("Segoe UI", 9F);
            dtpHasta.Format = DateTimePickerFormat.Short;
            dtpHasta.Location = new Point(430, 12);
            dtpHasta.Margin = new Padding(0, 0, 8, 0);
            dtpHasta.Name = "dtpHasta";
            dtpHasta.Size = new Size(136, 36);
            dtpHasta.TabIndex = 3;
            // 
            // btnFiltrar
            // 
            btnFiltrar.BackColor = Color.FromArgb(37, 99, 235);
            btnFiltrar.Cursor = Cursors.Hand;
            btnFiltrar.Dock = DockStyle.Fill;
            btnFiltrar.FlatAppearance.BorderSize = 0;
            btnFiltrar.FlatStyle = FlatStyle.Flat;
            btnFiltrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnFiltrar.ForeColor = Color.White;
            btnFiltrar.Location = new Point(854, 12);
            btnFiltrar.Margin = new Padding(0);
            btnFiltrar.Name = "btnFiltrar";
            btnFiltrar.Size = new Size(110, 36);
            btnFiltrar.TabIndex = 4;
            btnFiltrar.Text = "Filtrar";
            btnFiltrar.UseVisualStyleBackColor = false;
            btnFiltrar.Click += btnFiltrar_Click;
            // 
            // pnlResumen
            // 
            pnlResumen.BackColor = Color.White;
            pnlResumen.Controls.Add(lblResumen);
            pnlResumen.Dock = DockStyle.Fill;
            pnlResumen.Location = new Point(0, 68);
            pnlResumen.Margin = new Padding(0, 0, 0, 10);
            pnlResumen.Name = "pnlResumen";
            pnlResumen.Padding = new Padding(12);
            pnlResumen.Size = new Size(976, 56);
            pnlResumen.TabIndex = 0;
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = false;
            lblResumen.Dock = DockStyle.Fill;
            lblResumen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResumen.ForeColor = Color.FromArgb(15, 23, 42);
            lblResumen.Location = new Point(12, 8);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(952, 40);
            lblResumen.TabIndex = 0;
            lblResumen.Text = "Ventas listadas: 0   |   Total: RD$ 0.00";
            lblResumen.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpGrillas
            // 
            tlpGrillas.BackColor = Color.FromArgb(244, 246, 249);
            tlpGrillas.ColumnCount = 2;
            tlpGrillas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpGrillas.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpGrillas.Controls.Add(pnlVentas, 0, 0);
            tlpGrillas.Controls.Add(pnlDetalle, 1, 0);
            tlpGrillas.Dock = DockStyle.Fill;
            tlpGrillas.Location = new Point(0, 116);
            tlpGrillas.Margin = new Padding(0);
            tlpGrillas.Name = "tlpGrillas";
            tlpGrillas.RowCount = 1;
            tlpGrillas.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpGrillas.Size = new Size(976, 434);
            tlpGrillas.TabIndex = 1;
            // 
            // pnlVentas
            // 
            pnlVentas.BackColor = Color.White;
            pnlVentas.Controls.Add(tlpVentasContenido);
            pnlVentas.Dock = DockStyle.Fill;
            pnlVentas.Location = new Point(0, 0);
            pnlVentas.Margin = new Padding(0, 0, 6, 0);
            pnlVentas.Name = "pnlVentas";
            pnlVentas.Padding = new Padding(12);
            pnlVentas.Size = new Size(560, 434);
            pnlVentas.TabIndex = 0;
            // 
            // tlpVentasContenido
            // 
            tlpVentasContenido.BackColor = Color.White;
            tlpVentasContenido.ColumnCount = 1;
            tlpVentasContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVentasContenido.Controls.Add(lblTituloVentas, 0, 0);
            tlpVentasContenido.Controls.Add(dgvVentas, 0, 1);
            tlpVentasContenido.Dock = DockStyle.Fill;
            tlpVentasContenido.Location = new Point(12, 12);
            tlpVentasContenido.Margin = new Padding(0);
            tlpVentasContenido.Name = "tlpVentasContenido";
            tlpVentasContenido.RowCount = 2;
            tlpVentasContenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpVentasContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVentasContenido.Size = new Size(536, 410);
            tlpVentasContenido.TabIndex = 0;
            // 
            // lblTituloVentas
            // 
            lblTituloVentas.AutoSize = false;
            lblTituloVentas.Dock = DockStyle.Fill;
            lblTituloVentas.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloVentas.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloVentas.Location = new Point(0, 0);
            lblTituloVentas.Margin = new Padding(0);
            lblTituloVentas.Name = "lblTituloVentas";
            lblTituloVentas.Size = new Size(536, 24);
            lblTituloVentas.TabIndex = 0;
            lblTituloVentas.Text = "Ventas del período (clic para ver detalle)";
            lblTituloVentas.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVentas.ColumnHeadersHeight = 36;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVentas.Dock = DockStyle.Fill;
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.GridColor = Color.FromArgb(229, 231, 235);
            dgvVentas.Location = new Point(0, 30);
            dgvVentas.Margin = new Padding(0, 6, 0, 0);
            dgvVentas.Name = "dgvVentas";
            dgvVentas.ReadOnly = true;
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.RowTemplate.Height = 36;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(536, 380);
            dgvVentas.TabIndex = 1;
            dgvVentas.CellClick += dgvVentas_CellClick;
            // 
            // pnlDetalle
            // 
            pnlDetalle.BackColor = Color.White;
            pnlDetalle.Controls.Add(tlpDetalleContenido);
            pnlDetalle.Dock = DockStyle.Fill;
            pnlDetalle.Location = new Point(566, 0);
            pnlDetalle.Margin = new Padding(6, 0, 0, 0);
            pnlDetalle.Name = "pnlDetalle";
            pnlDetalle.Padding = new Padding(12);
            pnlDetalle.Size = new Size(410, 434);
            pnlDetalle.TabIndex = 1;
            // 
            // tlpDetalleContenido
            // 
            tlpDetalleContenido.BackColor = Color.White;
            tlpDetalleContenido.ColumnCount = 1;
            tlpDetalleContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetalleContenido.Controls.Add(lblTituloDetalle, 0, 0);
            tlpDetalleContenido.Controls.Add(lblPagoDetalle, 0, 1);
            tlpDetalleContenido.Controls.Add(dgvDetalles, 0, 2);
            tlpDetalleContenido.Dock = DockStyle.Fill;
            tlpDetalleContenido.Location = new Point(12, 12);
            tlpDetalleContenido.Margin = new Padding(0);
            tlpDetalleContenido.Name = "tlpDetalleContenido";
            tlpDetalleContenido.RowCount = 3;
            tlpDetalleContenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpDetalleContenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpDetalleContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpDetalleContenido.Size = new Size(386, 410);
            tlpDetalleContenido.TabIndex = 0;
            // 
            // lblTituloDetalle
            // 
            lblTituloDetalle.AutoSize = false;
            lblTituloDetalle.Dock = DockStyle.Fill;
            lblTituloDetalle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTituloDetalle.ForeColor = Color.FromArgb(15, 23, 42);
            lblTituloDetalle.Location = new Point(0, 0);
            lblTituloDetalle.Margin = new Padding(0);
            lblTituloDetalle.Name = "lblTituloDetalle";
            lblTituloDetalle.Size = new Size(386, 24);
            lblTituloDetalle.TabIndex = 0;
            lblTituloDetalle.Text = "Detalle de la venta";
            lblTituloDetalle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblPagoDetalle
            // 
            lblPagoDetalle.AutoSize = false;
            lblPagoDetalle.Dock = DockStyle.Fill;
            lblPagoDetalle.Font = new Font("Segoe UI", 8.75F);
            lblPagoDetalle.ForeColor = Color.FromArgb(71, 85, 105);
            lblPagoDetalle.Location = new Point(0, 24);
            lblPagoDetalle.Margin = new Padding(0);
            lblPagoDetalle.Name = "lblPagoDetalle";
            lblPagoDetalle.Size = new Size(386, 40);
            lblPagoDetalle.TabIndex = 1;
            lblPagoDetalle.Text = "";
            lblPagoDetalle.TextAlign = ContentAlignment.MiddleLeft;
            // dgvDetalles
            // 
            dgvDetalles.AllowUserToAddRows = false;
            dgvDetalles.AllowUserToDeleteRows = false;
            dgvDetalles.BackgroundColor = Color.White;
            dgvDetalles.BorderStyle = BorderStyle.None;
            dgvDetalles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalles.ColumnHeadersHeight = 36;
            dgvDetalles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalles.Dock = DockStyle.Fill;
            dgvDetalles.EnableHeadersVisualStyles = false;
            dgvDetalles.GridColor = Color.FromArgb(229, 231, 235);
            dgvDetalles.Location = new Point(0, 70);
            dgvDetalles.Margin = new Padding(0, 6, 0, 0);
            dgvDetalles.Name = "dgvDetalles";
            dgvDetalles.ReadOnly = true;
            dgvDetalles.RowHeadersVisible = false;
            dgvDetalles.RowTemplate.Height = 36;
            dgvDetalles.ScrollBars = ScrollBars.Vertical;
            dgvDetalles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalles.Size = new Size(386, 340);
            dgvDetalles.TabIndex = 1;
            // 
            // pnlBotones
            // 
            pnlBotones.BackColor = Color.FromArgb(244, 246, 249);
            pnlBotones.Controls.Add(btnCerrar);
            pnlBotones.Dock = DockStyle.Fill;
            pnlBotones.Location = new Point(0, 492);
            pnlBotones.Margin = new Padding(0);
            pnlBotones.Name = "pnlBotones";
            pnlBotones.Size = new Size(976, 44);
            pnlBotones.TabIndex = 2;
            // 
            // btnCerrar
            // 
            btnCerrar.BackColor = Color.FromArgb(51, 65, 85);
            btnCerrar.Cursor = Cursors.Hand;
            btnCerrar.Dock = DockStyle.Right;
            btnCerrar.FlatAppearance.BorderSize = 0;
            btnCerrar.FlatStyle = FlatStyle.Flat;
            btnCerrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnCerrar.ForeColor = Color.White;
            btnCerrar.Location = new Point(856, 5);
            btnCerrar.Margin = new Padding(0);
            btnCerrar.Name = "btnCerrar";
            btnCerrar.Size = new Size(120, 34);
            btnCerrar.TabIndex = 0;
            btnCerrar.Text = "Cerrar";
            btnCerrar.UseVisualStyleBackColor = false;
            btnCerrar.Click += btnCerrar_Click;
            // 
            // FormHistorial
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1000, 560);
            Controls.Add(tlpPrincipal);
            MinimumSize = new Size(760, 480);
            Name = "FormHistorial";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Historial de Ventas";
            Load += FormHistorial_Load;
            tlpPrincipal.ResumeLayout(false);
            tlpFiltros.ResumeLayout(false);
            pnlResumen.ResumeLayout(false);
            tlpGrillas.ResumeLayout(false);
            pnlVentas.ResumeLayout(false);
            tlpVentasContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            pnlDetalle.ResumeLayout(false);
            tlpDetalleContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDetalles).EndInit();
            pnlBotones.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tlpPrincipal;
        private TableLayoutPanel tlpFiltros;
        private Label lblPeriodo;
        private ComboBox cmbPeriodo;
        private DateTimePicker dtpDesde;
        private DateTimePicker dtpHasta;
        private Button btnFiltrar;
        private Panel pnlResumen;
        private Label lblResumen;
        private TableLayoutPanel tlpGrillas;
        private Panel pnlVentas;
        private TableLayoutPanel tlpVentasContenido;
        private Label lblTituloVentas;
        private DataGridView dgvVentas;
        private Panel pnlDetalle;
        private TableLayoutPanel tlpDetalleContenido;
        private Label lblTituloDetalle;
        private Label lblPagoDetalle;
        private DataGridView dgvDetalles;
        private Panel pnlBotones;
        private Button btnCerrar;
    }
}
