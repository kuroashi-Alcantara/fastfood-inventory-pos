namespace Sistema_simple_de_empanadas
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            btnGuardar = new Button();
            dgvProductos = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            btnAgregarCol = new DataGridViewButtonColumn();
            dgvCarrito = new DataGridView();
            Producto = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            btnEliminarCol = new DataGridViewButtonColumn();
            lblTotal = new Label();
            btnCobrar = new Button();
            txtBuscar = new TextBox();
            lblreporte = new Label();
            btnReporteDiario = new Button();
            btnHistorial = new Button();
            btnAgregarCategoria = new Button();
            lstFiltroCategorias = new ListBox();
            label1 = new Label();
            cmbCategoriasRegistro = new ComboBox();
            Limpiar = new Button();
            btnActualizar = new Button();
            btnInhabilitar = new Button();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            SuspendLayout();
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(12, 39);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(51, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(12, 67);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(123, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblPrecio
            // 
            lblPrecio.AutoSize = true;
            lblPrecio.Location = new Point(12, 160);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(40, 15);
            lblPrecio.TabIndex = 2;
            lblPrecio.Text = "Precio";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(12, 188);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(123, 23);
            txtPrecio.TabIndex = 3;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = Color.Honeydew;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.Location = new Point(12, 229);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(137, 66);
            btnGuardar.TabIndex = 4;
            btnGuardar.Text = "Guardar Producto";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { Id, Nombre, btnAgregarCol });
            dgvProductos.Location = new Point(155, 39);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.Size = new Size(518, 525);
            dgvProductos.TabIndex = 5;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            dgvProductos.CellContentDoubleClick += dgvProductos_CellContentDoubleClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.HeaderText = "Nombre";
            Nombre.Name = "Nombre";
            // 
            // btnAgregarCol
            // 
            btnAgregarCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = Color.Honeydew;
            dataGridViewCellStyle1.SelectionBackColor = Color.Honeydew;
            dataGridViewCellStyle1.SelectionForeColor = Color.Black;
            btnAgregarCol.DefaultCellStyle = dataGridViewCellStyle1;
            btnAgregarCol.FlatStyle = FlatStyle.Popup;
            btnAgregarCol.HeaderText = "Acciones";
            btnAgregarCol.Name = "btnAgregarCol";
            btnAgregarCol.Text = "Vender";
            btnAgregarCol.UseColumnTextForButtonValue = true;
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.ReadOnly = true;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCarrito.Columns.AddRange(new DataGridViewColumn[] { Producto, Precio, Cantidad, btnEliminarCol });
            dgvCarrito.Location = new Point(692, 55);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.Size = new Size(433, 329);
            dgvCarrito.TabIndex = 6;
            dgvCarrito.CellClick += dgvCarrito_CellClick;
            dgvCarrito.CellContentClick += dgvCarrito_CellContentClick;
            // 
            // Producto
            // 
            Producto.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Producto.FillWeight = 37.0370331F;
            Producto.HeaderText = "Producto";
            Producto.Name = "Producto";
            // 
            // Precio
            // 
            Precio.HeaderText = "Precio";
            Precio.Name = "Precio";
            Precio.Width = 70;
            // 
            // Cantidad
            // 
            Cantidad.FillWeight = 162.962967F;
            Cantidad.HeaderText = "Cantidad";
            Cantidad.Name = "Cantidad";
            Cantidad.Width = 65;
            // 
            // btnEliminarCol
            // 
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(255, 192, 192);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(255, 192, 192);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            btnEliminarCol.DefaultCellStyle = dataGridViewCellStyle2;
            btnEliminarCol.FlatStyle = FlatStyle.Popup;
            btnEliminarCol.HeaderText = "Acciones";
            btnEliminarCol.Name = "btnEliminarCol";
            btnEliminarCol.Text = "Quitar";
            btnEliminarCol.UseColumnTextForButtonValue = true;
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Location = new Point(692, 402);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(38, 15);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total: ";
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.Honeydew;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Location = new Point(692, 420);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(327, 45);
            btnCobrar.TabIndex = 8;
            btnCobrar.Text = "COBRAR VENTA";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // txtBuscar
            // 
            txtBuscar.Location = new Point(155, 10);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.Size = new Size(363, 23);
            txtBuscar.TabIndex = 9;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            // 
            // lblreporte
            // 
            lblreporte.AutoSize = true;
            lblreporte.Location = new Point(692, 468);
            lblreporte.Name = "lblreporte";
            lblreporte.Size = new Size(95, 15);
            lblreporte.TabIndex = 10;
            lblreporte.Text = "Reportes rápidos";
            // 
            // btnReporteDiario
            // 
            btnReporteDiario.BackColor = Color.Azure;
            btnReporteDiario.FlatStyle = FlatStyle.Flat;
            btnReporteDiario.Location = new Point(692, 497);
            btnReporteDiario.Name = "btnReporteDiario";
            btnReporteDiario.Size = new Size(327, 23);
            btnReporteDiario.TabIndex = 11;
            btnReporteDiario.Text = "Reporte de ventas de hoy";
            btnReporteDiario.UseVisualStyleBackColor = false;
            btnReporteDiario.Click += btnReporteDiario_Click;
            // 
            // btnHistorial
            // 
            btnHistorial.BackColor = Color.Azure;
            btnHistorial.FlatStyle = FlatStyle.Flat;
            btnHistorial.Location = new Point(692, 526);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(327, 23);
            btnHistorial.TabIndex = 12;
            btnHistorial.Text = "Historial";
            btnHistorial.UseVisualStyleBackColor = false;
            btnHistorial.Click += btnHistorial_Click;
            // 
            // btnAgregarCategoria
            // 
            btnAgregarCategoria.BackColor = Color.Honeydew;
            btnAgregarCategoria.FlatStyle = FlatStyle.Flat;
            btnAgregarCategoria.Location = new Point(2, 541);
            btnAgregarCategoria.Name = "btnAgregarCategoria";
            btnAgregarCategoria.Size = new Size(147, 23);
            btnAgregarCategoria.TabIndex = 13;
            btnAgregarCategoria.Text = "Agregar Categoría Nueva";
            btnAgregarCategoria.UseVisualStyleBackColor = false;
            btnAgregarCategoria.Click += btnAgregarCategoria_Click;
            // 
            // lstFiltroCategorias
            // 
            lstFiltroCategorias.FormattingEnabled = true;
            lstFiltroCategorias.ItemHeight = 15;
            lstFiltroCategorias.Location = new Point(2, 396);
            lstFiltroCategorias.Name = "lstFiltroCategorias";
            lstFiltroCategorias.Size = new Size(147, 139);
            lstFiltroCategorias.TabIndex = 14;
            lstFiltroCategorias.SelectedIndexChanged += lstFiltroCategorias_SelectedIndexChanged;
            lstFiltroCategorias.DoubleClick += lstFiltroCategorias_DoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 101);
            label1.Name = "label1";
            label1.Size = new Size(58, 15);
            label1.TabIndex = 15;
            label1.Text = "Categoría";
            // 
            // cmbCategoriasRegistro
            // 
            cmbCategoriasRegistro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoriasRegistro.FormattingEnabled = true;
            cmbCategoriasRegistro.Location = new Point(11, 128);
            cmbCategoriasRegistro.Name = "cmbCategoriasRegistro";
            cmbCategoriasRegistro.Size = new Size(121, 23);
            cmbCategoriasRegistro.TabIndex = 16;
            // 
            // Limpiar
            // 
            Limpiar.BackColor = Color.FloralWhite;
            Limpiar.FlatStyle = FlatStyle.Flat;
            Limpiar.Location = new Point(88, 301);
            Limpiar.Name = "Limpiar";
            Limpiar.Size = new Size(61, 23);
            Limpiar.TabIndex = 17;
            Limpiar.Text = "Limpiar";
            Limpiar.UseVisualStyleBackColor = false;
            Limpiar.Click += Limpiar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.AntiqueWhite;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Location = new Point(12, 301);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(75, 23);
            btnActualizar.TabIndex = 18;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnInhabilitar
            // 
            btnInhabilitar.BackColor = Color.RosyBrown;
            btnInhabilitar.FlatStyle = FlatStyle.Flat;
            btnInhabilitar.Location = new Point(11, 330);
            btnInhabilitar.Name = "btnInhabilitar";
            btnInhabilitar.Size = new Size(138, 23);
            btnInhabilitar.TabIndex = 19;
            btnInhabilitar.Text = "Eliminar Producto";
            btnInhabilitar.UseVisualStyleBackColor = false;
            btnInhabilitar.Click += btnInhabilitar_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 378);
            label2.Name = "label2";
            label2.Size = new Size(118, 15);
            label2.TabIndex = 20;
            label2.Text = "Categorías Existentes";
            // 
            // Form1
            // 
            AccessibleRole = AccessibleRole.None;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1137, 576);
            Controls.Add(label2);
            Controls.Add(btnInhabilitar);
            Controls.Add(btnActualizar);
            Controls.Add(Limpiar);
            Controls.Add(cmbCategoriasRegistro);
            Controls.Add(label1);
            Controls.Add(lstFiltroCategorias);
            Controls.Add(btnAgregarCategoria);
            Controls.Add(btnHistorial);
            Controls.Add(btnReporteDiario);
            Controls.Add(lblreporte);
            Controls.Add(txtBuscar);
            Controls.Add(btnCobrar);
            Controls.Add(lblTotal);
            Controls.Add(dgvCarrito);
            Controls.Add(dgvProductos);
            Controls.Add(btnGuardar);
            Controls.Add(txtPrecio);
            Controls.Add(lblPrecio);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Productos - Fast Food";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Button btnGuardar;
        private DataGridView dgvProductos;
        private DataGridView dgvCarrito;
        private Label lblTotal;
        private Button btnCobrar;
        private TextBox txtBuscar;
        private Label lblreporte;
        private Button btnReporteDiario;
        private Button btnHistorial;
        private Button btnAgregarCategoria;
        private ListBox lstFiltroCategorias;
        private Label label1;
        private ComboBox cmbCategoriasRegistro;
        private Button Limpiar;
        private Button btnActualizar;
        private Button btnInhabilitar;
        private Label label2;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewButtonColumn btnAgregarCol;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewButtonColumn btnEliminarCol;
    }
}
