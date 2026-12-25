namespace Sistema_simple_de_empanadas
{
    partial class Form1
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            tabControl1 = new TabControl();
            tabPuntoVenta = new TabPage();
            tlpVenta = new TableLayoutPanel();
            pnlCategorias = new Panel();
            tlpCategorias = new TableLayoutPanel();
            lblCategoriasTitulo = new Label();
            btnTodos = new Button();
            lstFiltroCategorias = new ListBox();
            pnlProductos = new Panel();
            tlpProductos = new TableLayoutPanel();
            lblProductosTitulo = new Label();
            tlpBusqueda = new TableLayoutPanel();
            txtBuscar = new TextBox();
            btnLimpiarBusqueda = new Button();
            dgvProductos = new DataGridView();
            Id = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Categoria = new DataGridViewTextBoxColumn();
            Precio = new DataGridViewTextBoxColumn();
            Stock = new DataGridViewTextBoxColumn();
            ControlaStock = new DataGridViewTextBoxColumn();
            btnAgregarCol = new DataGridViewButtonColumn();
            pnlCobro = new Panel();
            tlpCobro = new TableLayoutPanel();
            lblCarritoTitulo = new Label();
            dgvCarrito = new DataGridView();
            ProductoId = new DataGridViewTextBoxColumn();
            Producto = new DataGridViewTextBoxColumn();
            PrecioCarrito = new DataGridViewTextBoxColumn();
            Cantidad = new DataGridViewTextBoxColumn();
            Subtotal = new DataGridViewTextBoxColumn();
            btnEliminarCol = new DataGridViewButtonColumn();
            pnlTotal = new Panel();
            lblTotal = new Label();
            tlpPago = new TableLayoutPanel();
            cmbMetodoPago = new ComboBox();
            txtMontoRecibido = new TextBox();
            lblHintEfectivo = new Label();
            lblDevuelta = new Label();
            btnCobrar = new Button();
            btnVaciarCarrito = new Button();
            lblreporte = new Label();
            tlpReportes = new TableLayoutPanel();
            btnReporteDiario = new Button();
            btnHistorial = new Button();
            tabInventario = new TabPage();
            tlpInventario = new TableLayoutPanel();
            pnlFormularioProducto = new Panel();
            tlpForm = new TableLayoutPanel();
            lblFormularioTitulo = new Label();
            lblNombre = new Label();
            txtNombre = new TextBox();
            label1 = new Label();
            cmbCategoriasRegistro = new ComboBox();
            lblPrecio = new Label();
            txtPrecio = new TextBox();
            lblStock = new Label();
            numStock = new NumericUpDown();
            btnGuardar = new Button();
            btnActualizar = new Button();
            Limpiar = new Button();
            btnInhabilitar = new Button();
            chkControlaStock = new CheckBox();
            tlpCatalogo = new TableLayoutPanel();
            pnlCatalogo = new Panel();
            tlpCatalogoContenido = new TableLayoutPanel();
            pnlCatalogoHeader = new TableLayoutPanel();
            lblCatalogoTitulo = new Label();
            chkVerInhabilitados = new CheckBox();
            dgvCatalogo = new DataGridView();
            IdCatalogo = new DataGridViewTextBoxColumn();
            NombreCatalogo = new DataGridViewTextBoxColumn();
            CategoriaCatalogo = new DataGridViewTextBoxColumn();
            PrecioCatalogo = new DataGridViewTextBoxColumn();
            StockCatalogo = new DataGridViewTextBoxColumn();
            ControlaCatalogo = new DataGridViewTextBoxColumn();
            pnlCategoriasGestion = new Panel();
            tlpCategoriasContenido = new TableLayoutPanel();
            pnlCategoriasHeader = new TableLayoutPanel();
            label2 = new Label();
            chkVerInhabilitadas = new CheckBox();
            tlpCatGestion = new TableLayoutPanel();
            lstCategorias = new ListBox();
            tlpCatBotones = new TableLayoutPanel();
            btnAgregarCategoria = new Button();
            btnInhabilitarCategoria = new Button();
            tabControl1.SuspendLayout();
            tabPuntoVenta.SuspendLayout();
            tlpVenta.SuspendLayout();
            pnlCategorias.SuspendLayout();
            tlpCategorias.SuspendLayout();
            pnlProductos.SuspendLayout();
            tlpProductos.SuspendLayout();
            tlpBusqueda.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            pnlCobro.SuspendLayout();
            tlpCobro.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).BeginInit();
            pnlTotal.SuspendLayout();
            tlpPago.SuspendLayout();
            tlpReportes.SuspendLayout();
            tabInventario.SuspendLayout();
            tlpInventario.SuspendLayout();
            pnlFormularioProducto.SuspendLayout();
            tlpForm.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numStock).BeginInit();
            tlpCatalogo.SuspendLayout();
            pnlCatalogo.SuspendLayout();
            tlpCatalogoContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).BeginInit();
            pnlCategoriasGestion.SuspendLayout();
            tlpCategoriasContenido.SuspendLayout();
            tlpCatGestion.SuspendLayout();
            tlpCatBotones.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPuntoVenta);
            tabControl1.Controls.Add(tabInventario);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabControl1.HotTrack = true;
            tabControl1.Location = new Point(12, 12);
            tabControl1.Margin = new Padding(0);
            tabControl1.Name = "tabControl1";
            tabControl1.Padding = new Point(16, 6);
            tabControl1.SizeMode = TabSizeMode.Normal;
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1256, 696);
            tabControl1.TabIndex = 0;
            tabControl1.DrawItem += tabControl1_DrawItem;
            // 
            // tabPuntoVenta
            // 
            tabPuntoVenta.BackColor = Color.FromArgb(244, 246, 249);
            tabPuntoVenta.Controls.Add(tlpVenta);
            tabPuntoVenta.Location = new Point(4, 34);
            tabPuntoVenta.Margin = new Padding(0);
            tabPuntoVenta.Name = "tabPuntoVenta";
            tabPuntoVenta.Padding = new Padding(12);
            tabPuntoVenta.Size = new Size(1248, 658);
            tabPuntoVenta.TabIndex = 0;
            tabPuntoVenta.Text = "Punto de Venta";
            // 
            // tlpVenta
            // 
            tlpVenta.BackColor = Color.FromArgb(244, 246, 249);
            tlpVenta.ColumnCount = 3;
            tlpVenta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
            tlpVenta.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpVenta.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 414F));
            tlpVenta.Controls.Add(pnlCategorias, 0, 0);
            tlpVenta.Controls.Add(pnlProductos, 1, 0);
            tlpVenta.Controls.Add(pnlCobro, 2, 0);
            tlpVenta.Dock = DockStyle.Fill;
            tlpVenta.Location = new Point(12, 12);
            tlpVenta.Margin = new Padding(0);
            tlpVenta.Name = "tlpVenta";
            tlpVenta.RowCount = 1;
            tlpVenta.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpVenta.Size = new Size(1224, 634);
            tlpVenta.TabIndex = 0;
            // 
            // pnlCategorias
            // 
            pnlCategorias.BackColor = Color.White;
            pnlCategorias.Controls.Add(tlpCategorias);
            pnlCategorias.Dock = DockStyle.Fill;
            pnlCategorias.Location = new Point(0, 0);
            pnlCategorias.Margin = new Padding(0, 0, 6, 0);
            pnlCategorias.Name = "pnlCategorias";
            pnlCategorias.Padding = new Padding(12);
            pnlCategorias.Size = new Size(164, 634);
            pnlCategorias.TabIndex = 0;
            // 
            // tlpCategorias
            // 
            tlpCategorias.BackColor = Color.White;
            tlpCategorias.ColumnCount = 1;
            tlpCategorias.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCategorias.Controls.Add(lblCategoriasTitulo, 0, 0);
            tlpCategorias.Controls.Add(btnTodos, 0, 1);
            tlpCategorias.Controls.Add(lstFiltroCategorias, 0, 2);
            tlpCategorias.Dock = DockStyle.Fill;
            tlpCategorias.Location = new Point(12, 12);
            tlpCategorias.Margin = new Padding(0);
            tlpCategorias.Name = "tlpCategorias";
            tlpCategorias.RowCount = 3;
            tlpCategorias.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpCategorias.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpCategorias.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCategorias.Size = new Size(140, 610);
            tlpCategorias.TabIndex = 0;
            // 
            // lblCategoriasTitulo
            // 
            lblCategoriasTitulo.Dock = DockStyle.Fill;
            lblCategoriasTitulo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCategoriasTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblCategoriasTitulo.Location = new Point(0, 0);
            lblCategoriasTitulo.Margin = new Padding(0);
            lblCategoriasTitulo.Name = "lblCategoriasTitulo";
            lblCategoriasTitulo.Size = new Size(140, 24);
            lblCategoriasTitulo.TabIndex = 0;
            lblCategoriasTitulo.Text = "Categorías";
            lblCategoriasTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnTodos
            // 
            btnTodos.BackColor = Color.FromArgb(51, 65, 85);
            btnTodos.Cursor = Cursors.Hand;
            btnTodos.Dock = DockStyle.Fill;
            btnTodos.FlatAppearance.BorderSize = 0;
            btnTodos.FlatStyle = FlatStyle.Flat;
            btnTodos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnTodos.ForeColor = Color.White;
            btnTodos.Location = new Point(0, 28);
            btnTodos.Margin = new Padding(0, 4, 0, 6);
            btnTodos.Name = "btnTodos";
            btnTodos.Size = new Size(140, 32);
            btnTodos.TabIndex = 1;
            btnTodos.Text = "TODOS";
            btnTodos.UseVisualStyleBackColor = false;
            btnTodos.Click += btnTodos_Click;
            // 
            // lstFiltroCategorias
            // 
            lstFiltroCategorias.BackColor = Color.White;
            lstFiltroCategorias.BorderStyle = BorderStyle.None;
            lstFiltroCategorias.Dock = DockStyle.Fill;
            lstFiltroCategorias.Font = new Font("Segoe UI", 10F);
            lstFiltroCategorias.FormattingEnabled = true;
            lstFiltroCategorias.IntegralHeight = false;
            lstFiltroCategorias.ItemHeight = 17;
            lstFiltroCategorias.Location = new Point(0, 66);
            lstFiltroCategorias.Margin = new Padding(0);
            lstFiltroCategorias.Name = "lstFiltroCategorias";
            lstFiltroCategorias.Size = new Size(140, 544);
            lstFiltroCategorias.TabIndex = 2;
            lstFiltroCategorias.SelectedIndexChanged += lstFiltroCategorias_SelectedIndexChanged;
            // 
            // pnlProductos
            // 
            pnlProductos.BackColor = Color.White;
            pnlProductos.Controls.Add(tlpProductos);
            pnlProductos.Dock = DockStyle.Fill;
            pnlProductos.Location = new Point(170, 0);
            pnlProductos.Margin = new Padding(0, 0, 6, 0);
            pnlProductos.Name = "pnlProductos";
            pnlProductos.Padding = new Padding(12);
            pnlProductos.Size = new Size(668, 634);
            pnlProductos.TabIndex = 1;
            // 
            // tlpProductos
            // 
            tlpProductos.BackColor = Color.White;
            tlpProductos.ColumnCount = 1;
            tlpProductos.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpProductos.Controls.Add(lblProductosTitulo, 0, 0);
            tlpProductos.Controls.Add(tlpBusqueda, 0, 1);
            tlpProductos.Controls.Add(dgvProductos, 0, 2);
            tlpProductos.Dock = DockStyle.Fill;
            tlpProductos.Location = new Point(12, 12);
            tlpProductos.Margin = new Padding(0);
            tlpProductos.Name = "tlpProductos";
            tlpProductos.RowCount = 3;
            tlpProductos.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpProductos.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            tlpProductos.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpProductos.Size = new Size(610, 610);
            tlpProductos.TabIndex = 0;
            // 
            // lblProductosTitulo
            // 
            lblProductosTitulo.Dock = DockStyle.Fill;
            lblProductosTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblProductosTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblProductosTitulo.Location = new Point(0, 0);
            lblProductosTitulo.Margin = new Padding(0);
            lblProductosTitulo.Name = "lblProductosTitulo";
            lblProductosTitulo.Size = new Size(610, 24);
            lblProductosTitulo.TabIndex = 0;
            lblProductosTitulo.Text = "Productos disponibles";
            lblProductosTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpBusqueda
            // 
            tlpBusqueda.BackColor = Color.White;
            tlpBusqueda.ColumnCount = 2;
            tlpBusqueda.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBusqueda.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
            tlpBusqueda.Controls.Add(txtBuscar, 0, 0);
            tlpBusqueda.Controls.Add(btnLimpiarBusqueda, 1, 0);
            tlpBusqueda.Dock = DockStyle.Fill;
            tlpBusqueda.Location = new Point(0, 28);
            tlpBusqueda.Margin = new Padding(0, 4, 0, 8);
            tlpBusqueda.Name = "tlpBusqueda";
            tlpBusqueda.RowCount = 1;
            tlpBusqueda.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpBusqueda.Size = new Size(610, 30);
            tlpBusqueda.TabIndex = 1;
            // 
            // txtBuscar
            // 
            txtBuscar.BackColor = Color.White;
            txtBuscar.BorderStyle = BorderStyle.FixedSingle;
            txtBuscar.Dock = DockStyle.Fill;
            txtBuscar.Font = new Font("Segoe UI", 10F);
            txtBuscar.ForeColor = Color.FromArgb(15, 23, 42);
            txtBuscar.Location = new Point(0, 0);
            txtBuscar.Margin = new Padding(0, 0, 6, 0);
            txtBuscar.Name = "txtBuscar";
            txtBuscar.PlaceholderText = "Buscar producto...";
            txtBuscar.Size = new Size(514, 25);
            txtBuscar.TabIndex = 1;
            txtBuscar.TextChanged += txtBuscar_TextChanged;
            txtBuscar.KeyDown += txtBuscar_KeyDown;
            // 
            // btnLimpiarBusqueda
            // 
            btnLimpiarBusqueda.BackColor = Color.FromArgb(226, 232, 240);
            btnLimpiarBusqueda.Cursor = Cursors.Hand;
            btnLimpiarBusqueda.Dock = DockStyle.Fill;
            btnLimpiarBusqueda.FlatAppearance.BorderSize = 0;
            btnLimpiarBusqueda.FlatStyle = FlatStyle.Flat;
            btnLimpiarBusqueda.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLimpiarBusqueda.ForeColor = Color.FromArgb(71, 85, 105);
            btnLimpiarBusqueda.Location = new Point(520, 0);
            btnLimpiarBusqueda.Margin = new Padding(0);
            btnLimpiarBusqueda.Name = "btnLimpiarBusqueda";
            btnLimpiarBusqueda.Size = new Size(124, 34);
            btnLimpiarBusqueda.TabIndex = 2;
            btnLimpiarBusqueda.Text = "Limpiar búsqueda";
            btnLimpiarBusqueda.UseVisualStyleBackColor = false;
            btnLimpiarBusqueda.Click += btnLimpiarBusqueda_Click;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.None;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvProductos.ColumnHeadersHeight = 36;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProductos.Columns.AddRange(new DataGridViewColumn[] { Id, Nombre, Categoria, Precio, Stock, ControlaStock, btnAgregarCol });
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.GridColor = Color.FromArgb(229, 231, 235);
            dgvProductos.Location = new Point(0, 66);
            dgvProductos.Margin = new Padding(0);
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dgvProductos.RowTemplate.Height = 36;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(610, 544);
            dgvProductos.TabIndex = 3;
            dgvProductos.CellContentClick += dgvProductos_CellContentClick;
            dgvProductos.CellContentDoubleClick += dgvProductos_CellContentDoubleClick;
            // 
            // Id
            // 
            Id.DataPropertyName = "Id";
            Id.HeaderText = "Id";
            Id.Name = "Id";
            Id.ReadOnly = true;
            Id.Visible = false;
            // 
            // Nombre
            // 
            Nombre.DataPropertyName = "Nombre";
            Nombre.FillWeight = 42F;
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 130;
            Nombre.Name = "Nombre";
            Nombre.ReadOnly = true;
            // 
            // Categoria
            // 
            Categoria.DataPropertyName = "Categoria";
            Categoria.FillWeight = 26F;
            Categoria.HeaderText = "Categoría";
            Categoria.MinimumWidth = 108;
            Categoria.Name = "Categoria";
            Categoria.ReadOnly = true;
            // 
            // Precio
            // 
            Precio.DataPropertyName = "Precio";
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle1.Format = "RD$ #,##0.00";
            Precio.DefaultCellStyle = dataGridViewCellStyle1;
            Precio.FillWeight = 22F;
            Precio.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            Precio.HeaderText = "Precio";
            Precio.MinimumWidth = 96;
            Precio.Name = "Precio";
            Precio.ReadOnly = true;
            // 
            // Stock
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Stock.DataPropertyName = "Stock";
            Stock.DefaultCellStyle = dataGridViewCellStyle8;
            Stock.FillWeight = 10F;
            Stock.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Stock.HeaderText = "Stock";
            Stock.MinimumWidth = 60;
            Stock.Name = "Stock";
            Stock.ReadOnly = true;
            // 
            // ControlaStock
            // 
            ControlaStock.DataPropertyName = "ControlaStock";
            ControlaStock.FillWeight = 1F;
            ControlaStock.HeaderText = "ControlaStock";
            ControlaStock.MinimumWidth = 2;
            ControlaStock.Name = "ControlaStock";
            ControlaStock.ReadOnly = true;
            ControlaStock.Visible = false;
            // 
            // btnAgregarCol
            // 
            btnAgregarCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(22, 163, 74);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(22, 163, 74);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            btnAgregarCol.DefaultCellStyle = dataGridViewCellStyle2;
            btnAgregarCol.FlatStyle = FlatStyle.Flat;
            btnAgregarCol.HeaderText = "Acción";
            btnAgregarCol.Name = "btnAgregarCol";
            btnAgregarCol.ReadOnly = true;
            btnAgregarCol.Text = "Vender";
            btnAgregarCol.ToolTipText = "Agregar al carrito";
            btnAgregarCol.UseColumnTextForButtonValue = true;
            btnAgregarCol.Width = 92;
            // 
            // pnlCobro
            // 
            pnlCobro.BackColor = Color.White;
            pnlCobro.Controls.Add(tlpCobro);
            pnlCobro.Dock = DockStyle.Fill;
            pnlCobro.Location = new Point(884, 0);
            pnlCobro.Margin = new Padding(6, 0, 0, 0);
            pnlCobro.Name = "pnlCobro";
            pnlCobro.Padding = new Padding(12);
            pnlCobro.Size = new Size(408, 634);
            pnlCobro.TabIndex = 2;
            // 
            // tlpCobro
            // 
            tlpCobro.BackColor = Color.White;
            tlpCobro.ColumnCount = 1;
            tlpCobro.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCobro.Controls.Add(lblCarritoTitulo, 0, 0);
            tlpCobro.Controls.Add(dgvCarrito, 0, 1);
            tlpCobro.Controls.Add(pnlTotal, 0, 2);
            tlpCobro.Controls.Add(tlpPago, 0, 3);
            tlpCobro.Controls.Add(btnCobrar, 0, 4);
            tlpCobro.Controls.Add(btnVaciarCarrito, 0, 5);
            tlpCobro.Controls.Add(lblreporte, 0, 6);
            tlpCobro.Controls.Add(tlpReportes, 0, 7);
            tlpCobro.Dock = DockStyle.Fill;
            tlpCobro.Location = new Point(12, 12);
            tlpCobro.Margin = new Padding(0);
            tlpCobro.Name = "tlpCobro";
            tlpCobro.RowCount = 8;
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 58F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpCobro.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpCobro.Size = new Size(384, 610);
            tlpCobro.TabIndex = 0;
            // 
            // lblCarritoTitulo
            // 
            lblCarritoTitulo.Dock = DockStyle.Fill;
            lblCarritoTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCarritoTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblCarritoTitulo.Location = new Point(0, 0);
            lblCarritoTitulo.Margin = new Padding(0);
            lblCarritoTitulo.Name = "lblCarritoTitulo";
            lblCarritoTitulo.Size = new Size(384, 22);
            lblCarritoTitulo.TabIndex = 0;
            lblCarritoTitulo.Text = "Carrito";
            lblCarritoTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // dgvCarrito
            // 
            dgvCarrito.AllowUserToAddRows = false;
            dgvCarrito.AllowUserToDeleteRows = false;
            dgvCarrito.BackgroundColor = Color.White;
            dgvCarrito.BorderStyle = BorderStyle.None;
            dgvCarrito.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCarrito.ColumnHeadersHeight = 36;
            dgvCarrito.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCarrito.Columns.AddRange(new DataGridViewColumn[] { ProductoId, Producto, PrecioCarrito, Cantidad, Subtotal, btnEliminarCol });
            dgvCarrito.Dock = DockStyle.Fill;
            dgvCarrito.EnableHeadersVisualStyles = false;
            dgvCarrito.GridColor = Color.FromArgb(229, 231, 235);
            dgvCarrito.Location = new Point(0, 26);
            dgvCarrito.Margin = new Padding(0, 4, 0, 8);
            dgvCarrito.MinimumSize = new Size(0, 120);
            dgvCarrito.Name = "dgvCarrito";
            dgvCarrito.ReadOnly = true;
            dgvCarrito.RowHeadersVisible = false;
            dgvCarrito.RowTemplate.Height = 36;
            dgvCarrito.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCarrito.Size = new Size(384, 382);
            dgvCarrito.TabIndex = 1;
            dgvCarrito.CellContentClick += dgvCarrito_CellContentClick;
            dgvCarrito.CellContentDoubleClick += dgvCarrito_CellContentDoubleClick;
            // 
            // ProductoId
            // 
            ProductoId.DataPropertyName = "ProductoId";
            ProductoId.HeaderText = "ProductoId";
            ProductoId.Name = "ProductoId";
            ProductoId.ReadOnly = true;
            ProductoId.Visible = false;
            // 
            // Producto
            // 
            Producto.FillWeight = 24F;
            Producto.HeaderText = "Producto";
            Producto.MinimumWidth = 76;
            Producto.Name = "Producto";
            Producto.ReadOnly = true;
            // 
            // PrecioCarrito
            // 
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle3.Format = "RD$ #,##0.00";
            PrecioCarrito.DefaultCellStyle = dataGridViewCellStyle3;
            PrecioCarrito.FillWeight = 25F;
            PrecioCarrito.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            PrecioCarrito.HeaderText = "Precio";
            PrecioCarrito.MinimumWidth = 80;
            PrecioCarrito.Name = "Precio";
            PrecioCarrito.ReadOnly = true;
            // 
            // Cantidad
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleCenter;
            Cantidad.DefaultCellStyle = dataGridViewCellStyle4;
            Cantidad.FillWeight = 23F;
            Cantidad.HeaderText = "Cantidad";
            Cantidad.MinimumWidth = 72;
            Cantidad.Name = "Cantidad";
            Cantidad.ReadOnly = true;
            // 
            // Subtotal
            // 
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle5.Format = "RD$ #,##0.00";
            Subtotal.DefaultCellStyle = dataGridViewCellStyle5;
            Subtotal.FillWeight = 25F;
            Subtotal.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            Subtotal.HeaderText = "Subtotal";
            Subtotal.MinimumWidth = 80;
            Subtotal.Name = "Subtotal";
            Subtotal.ReadOnly = true;
            // 
            // btnEliminarCol
            // 
            btnEliminarCol.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = Color.FromArgb(254, 226, 226);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(220, 38, 38);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(254, 226, 226);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(220, 38, 38);
            btnEliminarCol.DefaultCellStyle = dataGridViewCellStyle6;
            btnEliminarCol.FlatStyle = FlatStyle.Flat;
            btnEliminarCol.HeaderText = "Quitar";
            btnEliminarCol.Name = "btnEliminarCol";
            btnEliminarCol.ReadOnly = true;
            btnEliminarCol.Text = "−";
            btnEliminarCol.ToolTipText = "Restar 1 unidad o quitar del carrito";
            btnEliminarCol.UseColumnTextForButtonValue = true;
            btnEliminarCol.Width = 58;
            // 
            // pnlTotal
            // 
            pnlTotal.BackColor = Color.FromArgb(239, 246, 255);
            pnlTotal.Controls.Add(lblTotal);
            pnlTotal.Dock = DockStyle.Fill;
            pnlTotal.Location = new Point(0, 416);
            pnlTotal.Margin = new Padding(0);
            pnlTotal.Name = "pnlTotal";
            pnlTotal.Padding = new Padding(10, 4, 10, 4);
            pnlTotal.Size = new Size(384, 58);
            pnlTotal.TabIndex = 2;
            // 
            // lblTotal
            // 
            lblTotal.Dock = DockStyle.Fill;
            lblTotal.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(15, 23, 42);
            lblTotal.Location = new Point(10, 4);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(364, 50);
            lblTotal.TabIndex = 2;
            lblTotal.Text = "Total: RD$ 0.00";
            lblTotal.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tlpPago
            // 
            tlpPago.BackColor = Color.White;
            tlpPago.ColumnCount = 2;
            tlpPago.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpPago.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpPago.Controls.Add(cmbMetodoPago, 0, 0);
            tlpPago.Controls.Add(txtMontoRecibido, 1, 0);
            tlpPago.Controls.Add(lblHintEfectivo, 0, 1);
            tlpPago.Controls.Add(lblDevuelta, 1, 1);
            tlpPago.Dock = DockStyle.Fill;
            tlpPago.Location = new Point(0, 478);
            tlpPago.Margin = new Padding(0, 6, 0, 6);
            tlpPago.Name = "tlpPago";
            tlpPago.RowCount = 2;
            tlpPago.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpPago.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpPago.Size = new Size(384, 54);
            tlpPago.TabIndex = 3;
            // 
            // cmbMetodoPago
            // 
            cmbMetodoPago.BackColor = Color.White;
            cmbMetodoPago.Dock = DockStyle.Fill;
            cmbMetodoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMetodoPago.FlatStyle = FlatStyle.Standard;
            cmbMetodoPago.Font = new Font("Segoe UI", 9F);
            cmbMetodoPago.ForeColor = Color.FromArgb(15, 23, 42);
            cmbMetodoPago.Items.AddRange(new object[] { "Efectivo", "Transferencia", "Tarjeta" });
            cmbMetodoPago.Location = new Point(0, 0);
            cmbMetodoPago.Margin = new Padding(0, 0, 8, 0);
            cmbMetodoPago.Name = "cmbMetodoPago";
            cmbMetodoPago.SelectedIndex = 0;
            cmbMetodoPago.Size = new Size(146, 25);
            cmbMetodoPago.TabIndex = 0;
            cmbMetodoPago.SelectedIndexChanged += MetodoPago_SelectedIndexChanged;
            // 
            // txtMontoRecibido
            // 
            txtMontoRecibido.BackColor = Color.White;
            txtMontoRecibido.BorderStyle = BorderStyle.FixedSingle;
            txtMontoRecibido.Dock = DockStyle.Fill;
            txtMontoRecibido.Font = new Font("Segoe UI", 9F);
            txtMontoRecibido.ForeColor = Color.FromArgb(15, 23, 42);
            txtMontoRecibido.Location = new Point(162, 0);
            txtMontoRecibido.Margin = new Padding(8, 0, 0, 0);
            txtMontoRecibido.Name = "txtMontoRecibido";
            txtMontoRecibido.PlaceholderText = "Paga con (opcional)";
            txtMontoRecibido.Size = new Size(222, 25);
            txtMontoRecibido.TabIndex = 1;
            txtMontoRecibido.TextChanged += ActualizarDevuelta;
            // 
            // lblHintEfectivo
            // 
            lblHintEfectivo.AutoSize = false;
            lblHintEfectivo.BackColor = Color.Transparent;
            lblHintEfectivo.Dock = DockStyle.Fill;
            lblHintEfectivo.Font = new Font("Segoe UI", 8F);
            lblHintEfectivo.ForeColor = Color.FromArgb(100, 116, 139);
            lblHintEfectivo.Location = new Point(0, 32);
            lblHintEfectivo.Margin = new Padding(0);
            lblHintEfectivo.Name = "lblHintEfectivo";
            lblHintEfectivo.Size = new Size(152, 22);
            lblHintEfectivo.TabIndex = 2;
            lblHintEfectivo.Text = "Vacío = pago exacto";
            lblHintEfectivo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblDevuelta
            // 
            lblDevuelta.AutoSize = false;
            lblDevuelta.BackColor = Color.Transparent;
            lblDevuelta.Dock = DockStyle.Fill;
            lblDevuelta.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDevuelta.ForeColor = Color.FromArgb(71, 85, 105);
            lblDevuelta.Location = new Point(162, 32);
            lblDevuelta.Margin = new Padding(8, 0, 0, 0);
            lblDevuelta.Name = "lblDevuelta";
            lblDevuelta.Size = new Size(222, 22);
            lblDevuelta.TabIndex = 3;
            lblDevuelta.Text = "Devuelta: RD$ 0.00";
            lblDevuelta.TextAlign = ContentAlignment.MiddleRight;
            // 
            // btnCobrar
            // 
            btnCobrar.BackColor = Color.FromArgb(22, 163, 74);
            btnCobrar.Cursor = Cursors.Hand;
            btnCobrar.Dock = DockStyle.Fill;
            btnCobrar.FlatAppearance.BorderSize = 0;
            btnCobrar.FlatStyle = FlatStyle.Flat;
            btnCobrar.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnCobrar.ForeColor = Color.White;
            btnCobrar.Location = new Point(0, 482);
            btnCobrar.Margin = new Padding(0, 8, 0, 6);
            btnCobrar.Name = "btnCobrar";
            btnCobrar.Size = new Size(384, 34);
            btnCobrar.TabIndex = 3;
            btnCobrar.Text = "COBRAR VENTA";
            btnCobrar.UseVisualStyleBackColor = false;
            btnCobrar.Click += btnCobrar_Click;
            // 
            // btnVaciarCarrito
            // 
            btnVaciarCarrito.BackColor = Color.FromArgb(254, 226, 226);
            btnVaciarCarrito.Cursor = Cursors.Hand;
            btnVaciarCarrito.Dock = DockStyle.Fill;
            btnVaciarCarrito.FlatAppearance.BorderSize = 0;
            btnVaciarCarrito.FlatStyle = FlatStyle.Flat;
            btnVaciarCarrito.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnVaciarCarrito.ForeColor = Color.FromArgb(220, 38, 38);
            btnVaciarCarrito.Location = new Point(0, 522);
            btnVaciarCarrito.Margin = new Padding(0, 0, 0, 8);
            btnVaciarCarrito.Name = "btnVaciarCarrito";
            btnVaciarCarrito.Size = new Size(384, 26);
            btnVaciarCarrito.TabIndex = 4;
            btnVaciarCarrito.Text = "Vaciar carrito";
            btnVaciarCarrito.UseVisualStyleBackColor = false;
            btnVaciarCarrito.Click += btnVaciarCarrito_Click;
            // 
            // lblreporte
            // 
            lblreporte.Dock = DockStyle.Fill;
            lblreporte.Font = new Font("Segoe UI", 8F);
            lblreporte.ForeColor = Color.FromArgb(71, 85, 105);
            lblreporte.Location = new Point(0, 556);
            lblreporte.Margin = new Padding(0);
            lblreporte.Name = "lblreporte";
            lblreporte.Size = new Size(384, 20);
            lblreporte.TabIndex = 5;
            lblreporte.Text = "Reportes";
            lblreporte.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // tlpReportes
            // 
            tlpReportes.BackColor = Color.White;
            tlpReportes.ColumnCount = 2;
            tlpReportes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpReportes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpReportes.Controls.Add(btnReporteDiario, 0, 0);
            tlpReportes.Controls.Add(btnHistorial, 1, 0);
            tlpReportes.Dock = DockStyle.Fill;
            tlpReportes.Location = new Point(0, 576);
            tlpReportes.Margin = new Padding(0);
            tlpReportes.Name = "tlpReportes";
            tlpReportes.RowCount = 1;
            tlpReportes.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpReportes.Size = new Size(384, 34);
            tlpReportes.TabIndex = 6;
            // 
            // btnReporteDiario
            // 
            btnReporteDiario.BackColor = Color.FromArgb(51, 65, 85);
            btnReporteDiario.Cursor = Cursors.Hand;
            btnReporteDiario.Dock = DockStyle.Fill;
            btnReporteDiario.FlatAppearance.BorderSize = 0;
            btnReporteDiario.FlatStyle = FlatStyle.Flat;
            btnReporteDiario.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            btnReporteDiario.ForeColor = Color.White;
            btnReporteDiario.Location = new Point(0, 0);
            btnReporteDiario.Margin = new Padding(0, 0, 4, 0);
            btnReporteDiario.Name = "btnReporteDiario";
            btnReporteDiario.Size = new Size(171, 34);
            btnReporteDiario.TabIndex = 6;
            btnReporteDiario.Text = "Reporte de ventas de hoy";
            btnReporteDiario.UseVisualStyleBackColor = false;
            btnReporteDiario.Click += btnReporteDiario_Click;
            // 
            // btnHistorial
            // 
            btnHistorial.BackColor = Color.FromArgb(51, 65, 85);
            btnHistorial.Cursor = Cursors.Hand;
            btnHistorial.Dock = DockStyle.Fill;
            btnHistorial.FlatAppearance.BorderSize = 0;
            btnHistorial.FlatStyle = FlatStyle.Flat;
            btnHistorial.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHistorial.ForeColor = Color.White;
            btnHistorial.Location = new Point(179, 0);
            btnHistorial.Margin = new Padding(4, 0, 0, 0);
            btnHistorial.Name = "btnHistorial";
            btnHistorial.Size = new Size(171, 34);
            btnHistorial.TabIndex = 7;
            btnHistorial.Text = "Historial";
            btnHistorial.UseVisualStyleBackColor = false;
            btnHistorial.Click += btnHistorial_Click;
            // 
            // tabInventario
            // 
            tabInventario.BackColor = Color.FromArgb(244, 246, 249);
            tabInventario.Controls.Add(tlpInventario);
            tabInventario.Location = new Point(4, 34);
            tabInventario.Margin = new Padding(0);
            tabInventario.Name = "tabInventario";
            tabInventario.Padding = new Padding(12);
            tabInventario.Size = new Size(1248, 658);
            tabInventario.TabIndex = 1;
            tabInventario.Text = "Inventario y Categorías";
            // 
            // tlpInventario
            // 
            tlpInventario.BackColor = Color.FromArgb(244, 246, 249);
            tlpInventario.ColumnCount = 2;
            tlpInventario.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 300F));
            tlpInventario.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInventario.Controls.Add(pnlFormularioProducto, 0, 0);
            tlpInventario.Controls.Add(tlpCatalogo, 1, 0);
            tlpInventario.Dock = DockStyle.Fill;
            tlpInventario.Location = new Point(12, 12);
            tlpInventario.Margin = new Padding(0);
            tlpInventario.Name = "tlpInventario";
            tlpInventario.RowCount = 1;
            tlpInventario.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpInventario.Size = new Size(1224, 634);
            tlpInventario.TabIndex = 0;
            // 
            // pnlFormularioProducto
            // 
            pnlFormularioProducto.BackColor = Color.White;
            pnlFormularioProducto.Controls.Add(tlpForm);
            pnlFormularioProducto.Dock = DockStyle.Fill;
            pnlFormularioProducto.Location = new Point(0, 0);
            pnlFormularioProducto.Margin = new Padding(0, 0, 8, 0);
            pnlFormularioProducto.Name = "pnlFormularioProducto";
            pnlFormularioProducto.Padding = new Padding(16);
            pnlFormularioProducto.Size = new Size(292, 634);
            pnlFormularioProducto.TabIndex = 0;
            // 
            // tlpForm
            // 
            tlpForm.BackColor = Color.White;
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Controls.Add(lblFormularioTitulo, 0, 0);
            tlpForm.Controls.Add(lblNombre, 0, 1);
            tlpForm.Controls.Add(txtNombre, 0, 2);
            tlpForm.Controls.Add(label1, 0, 3);
            tlpForm.Controls.Add(cmbCategoriasRegistro, 0, 4);
            tlpForm.Controls.Add(lblPrecio, 0, 5);
            tlpForm.Controls.Add(txtPrecio, 0, 6);
            tlpForm.Controls.Add(chkControlaStock, 0, 7);
            tlpForm.Controls.Add(lblStock, 0, 8);
            tlpForm.Controls.Add(numStock, 0, 9);
            tlpForm.Controls.Add(btnGuardar, 0, 10);
            tlpForm.Controls.Add(btnActualizar, 0, 11);
            tlpForm.Controls.Add(Limpiar, 0, 12);
            tlpForm.Controls.Add(btnInhabilitar, 0, 13);
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Location = new Point(16, 16);
            tlpForm.Margin = new Padding(0);
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 15;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.Size = new Size(260, 602);
            tlpForm.TabIndex = 0;
            // 
            // lblFormularioTitulo
            // 
            lblFormularioTitulo.Dock = DockStyle.Fill;
            lblFormularioTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblFormularioTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblFormularioTitulo.Location = new Point(0, 0);
            lblFormularioTitulo.Margin = new Padding(0);
            lblFormularioTitulo.Name = "lblFormularioTitulo";
            lblFormularioTitulo.Size = new Size(260, 26);
            lblFormularioTitulo.TabIndex = 0;
            lblFormularioTitulo.Text = "Datos del producto";
            lblFormularioTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lblNombre
            // 
            lblNombre.Dock = DockStyle.Fill;
            lblNombre.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblNombre.ForeColor = Color.FromArgb(15, 23, 42);
            lblNombre.Location = new Point(0, 30);
            lblNombre.Margin = new Padding(0, 3, 0, 4);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(260, 14);
            lblNombre.TabIndex = 1;
            lblNombre.Text = "Nombre";
            lblNombre.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtNombre
            // 
            txtNombre.BackColor = Color.White;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.Dock = DockStyle.Fill;
            txtNombre.Font = new Font("Segoe UI", 10F);
            txtNombre.ForeColor = Color.FromArgb(15, 23, 42);
            txtNombre.Location = new Point(0, 46);
            txtNombre.Margin = new Padding(0, 0, 0, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(260, 25);
            txtNombre.TabIndex = 2;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(15, 23, 42);
            label1.Location = new Point(0, 78);
            label1.Margin = new Padding(0, 3, 0, 4);
            label1.Name = "label1";
            label1.Size = new Size(260, 14);
            label1.TabIndex = 3;
            label1.Text = "Categoría";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // cmbCategoriasRegistro
            // 
            cmbCategoriasRegistro.BackColor = Color.White;
            cmbCategoriasRegistro.Dock = DockStyle.Fill;
            cmbCategoriasRegistro.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoriasRegistro.FlatStyle = FlatStyle.Standard;
            cmbCategoriasRegistro.Font = new Font("Segoe UI", 10F);
            cmbCategoriasRegistro.ForeColor = Color.FromArgb(15, 23, 42);
            cmbCategoriasRegistro.FormattingEnabled = true;
            cmbCategoriasRegistro.Location = new Point(0, 94);
            cmbCategoriasRegistro.Margin = new Padding(0, 0, 0, 4);
            cmbCategoriasRegistro.Name = "cmbCategoriasRegistro";
            cmbCategoriasRegistro.Size = new Size(260, 25);
            cmbCategoriasRegistro.TabIndex = 4;
            // 
            // lblPrecio
            // 
            lblPrecio.Dock = DockStyle.Fill;
            lblPrecio.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblPrecio.ForeColor = Color.FromArgb(15, 23, 42);
            lblPrecio.Location = new Point(0, 126);
            lblPrecio.Margin = new Padding(0, 3, 0, 4);
            lblPrecio.Name = "lblPrecio";
            lblPrecio.Size = new Size(260, 14);
            lblPrecio.TabIndex = 5;
            lblPrecio.Text = "Precio";
            lblPrecio.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtPrecio
            // 
            txtPrecio.BackColor = Color.White;
            txtPrecio.BorderStyle = BorderStyle.FixedSingle;
            txtPrecio.Dock = DockStyle.Fill;
            txtPrecio.Font = new Font("Segoe UI", 10F);
            txtPrecio.ForeColor = Color.FromArgb(15, 23, 42);
            txtPrecio.Location = new Point(0, 142);
            txtPrecio.Margin = new Padding(0, 0, 0, 4);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(260, 25);
            txtPrecio.TabIndex = 6;
            // 
            // 
            // chkControlaStock
            // 
            chkControlaStock.AutoSize = true;
            chkControlaStock.Dock = DockStyle.Fill;
            chkControlaStock.Font = new Font("Segoe UI", 9F);
            chkControlaStock.ForeColor = Color.FromArgb(15, 23, 42);
            chkControlaStock.Location = new Point(0, 170);
            chkControlaStock.Margin = new Padding(0, 3, 0, 4);
            chkControlaStock.Name = "chkControlaStock";
            chkControlaStock.Size = new Size(260, 24);
            chkControlaStock.TabIndex = 7;
            chkControlaStock.Text = "Controlar stock";
            chkControlaStock.UseVisualStyleBackColor = true;
            chkControlaStock.CheckedChanged += chkControlaStock_CheckedChanged;
            // 
            // lblStock
            // 
            lblStock.Dock = DockStyle.Fill;
            lblStock.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblStock.ForeColor = Color.FromArgb(15, 23, 42);
            lblStock.Location = new Point(0, 198);
            lblStock.Margin = new Padding(0, 3, 0, 4);
            lblStock.Name = "lblStock";
            lblStock.Size = new Size(260, 15);
            lblStock.TabIndex = 8;
            lblStock.Text = "Stock";
            lblStock.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numStock
            // 
            numStock.BackColor = Color.White;
            numStock.BorderStyle = BorderStyle.FixedSingle;
            numStock.Dock = DockStyle.Fill;
            numStock.Enabled = false;
            numStock.Font = new Font("Segoe UI", 10F);
            numStock.ForeColor = Color.FromArgb(15, 23, 42);
            numStock.Location = new Point(0, 216);
            numStock.Margin = new Padding(0, 0, 0, 4);
            numStock.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numStock.Minimum = new decimal(new int[] { 0, 0, 0, 0 });
            numStock.Name = "numStock";
            numStock.Size = new Size(260, 25);
            numStock.TabIndex = 9;
            numStock.Value = new decimal(new int[] { 0, 0, 0, 0 });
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
            btnGuardar.Location = new Point(0, 180);
            btnGuardar.Margin = new Padding(0, 10, 0, 0);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(260, 28);
            btnGuardar.TabIndex = 7;
            btnGuardar.Text = "Guardar Producto";
            btnGuardar.UseVisualStyleBackColor = false;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.BackColor = Color.FromArgb(37, 99, 235);
            btnActualizar.Cursor = Cursors.Hand;
            btnActualizar.Dock = DockStyle.Fill;
            btnActualizar.FlatAppearance.BorderSize = 0;
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnActualizar.ForeColor = Color.White;
            btnActualizar.Location = new Point(0, 218);
            btnActualizar.Margin = new Padding(0, 10, 0, 0);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(260, 28);
            btnActualizar.TabIndex = 8;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = false;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // Limpiar
            // 
            Limpiar.BackColor = Color.FromArgb(216, 224, 234);
            Limpiar.Cursor = Cursors.Hand;
            Limpiar.Dock = DockStyle.Fill;
            Limpiar.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
            Limpiar.FlatAppearance.BorderSize = 1;
            Limpiar.FlatStyle = FlatStyle.Flat;
            Limpiar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Limpiar.ForeColor = Color.FromArgb(71, 85, 105);
            Limpiar.Location = new Point(0, 256);
            Limpiar.Margin = new Padding(0, 10, 0, 0);
            Limpiar.Name = "Limpiar";
            Limpiar.Size = new Size(260, 24);
            Limpiar.TabIndex = 9;
            Limpiar.Text = "Limpiar";
            Limpiar.UseVisualStyleBackColor = false;
            Limpiar.Click += Limpiar_Click;
            // 
            // btnInhabilitar
            // 
            btnInhabilitar.BackColor = Color.FromArgb(220, 38, 38);
            btnInhabilitar.Cursor = Cursors.Hand;
            btnInhabilitar.Dock = DockStyle.Fill;
            btnInhabilitar.FlatAppearance.BorderSize = 0;
            btnInhabilitar.FlatStyle = FlatStyle.Flat;
            btnInhabilitar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInhabilitar.ForeColor = Color.White;
            btnInhabilitar.Location = new Point(0, 290);
            btnInhabilitar.Margin = new Padding(0, 10, 0, 0);
            btnInhabilitar.Name = "btnInhabilitar";
            btnInhabilitar.Size = new Size(260, 28);
            btnInhabilitar.TabIndex = 10;
            btnInhabilitar.Text = "Inhabilitar Producto";
            btnInhabilitar.UseVisualStyleBackColor = false;
            btnInhabilitar.Click += btnInhabilitar_Click;
            // 
            // tlpCatalogo
            // 
            tlpCatalogo.BackColor = Color.FromArgb(244, 246, 249);
            tlpCatalogo.ColumnCount = 1;
            tlpCatalogo.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalogo.Controls.Add(pnlCatalogo, 0, 0);
            tlpCatalogo.Controls.Add(pnlCategoriasGestion, 0, 1);
            tlpCatalogo.Dock = DockStyle.Fill;
            tlpCatalogo.Location = new Point(300, 0);
            tlpCatalogo.Margin = new Padding(0);
            tlpCatalogo.Name = "tlpCatalogo";
            tlpCatalogo.RowCount = 2;
            tlpCatalogo.RowStyles.Add(new RowStyle(SizeType.Percent, 64F));
            tlpCatalogo.RowStyles.Add(new RowStyle(SizeType.Percent, 36F));
            tlpCatalogo.Size = new Size(924, 634);
            tlpCatalogo.TabIndex = 1;
            // 
            // pnlCatalogo
            // 
            pnlCatalogo.BackColor = Color.White;
            pnlCatalogo.Controls.Add(tlpCatalogoContenido);
            pnlCatalogo.Dock = DockStyle.Fill;
            pnlCatalogo.Location = new Point(0, 0);
            pnlCatalogo.Margin = new Padding(0, 0, 0, 8);
            pnlCatalogo.Name = "pnlCatalogo";
            pnlCatalogo.Padding = new Padding(12);
            pnlCatalogo.Size = new Size(924, 397);
            pnlCatalogo.TabIndex = 0;
            // 
            // tlpCatalogoContenido
            // 
            tlpCatalogoContenido.BackColor = Color.White;
            tlpCatalogoContenido.ColumnCount = 1;
            tlpCatalogoContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalogoContenido.Controls.Add(pnlCatalogoHeader, 0, 0);
            tlpCatalogoContenido.Controls.Add(dgvCatalogo, 0, 1);
            tlpCatalogoContenido.Dock = DockStyle.Fill;
            tlpCatalogoContenido.Location = new Point(12, 12);
            tlpCatalogoContenido.Margin = new Padding(0);
            tlpCatalogoContenido.Name = "tlpCatalogoContenido";
            tlpCatalogoContenido.RowCount = 2;
            tlpCatalogoContenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpCatalogoContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatalogoContenido.Size = new Size(900, 373);
            tlpCatalogoContenido.TabIndex = 0;
            // 
            // pnlCatalogoHeader
            // 
            pnlCatalogoHeader.BackColor = Color.White;
            pnlCatalogoHeader.ColumnCount = 2;
            pnlCatalogoHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlCatalogoHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlCatalogoHeader.Controls.Add(lblCatalogoTitulo, 0, 0);
            pnlCatalogoHeader.Controls.Add(chkVerInhabilitados, 1, 0);
            pnlCatalogoHeader.Dock = DockStyle.Fill;
            pnlCatalogoHeader.Location = new Point(0, 0);
            pnlCatalogoHeader.Margin = new Padding(0);
            pnlCatalogoHeader.Name = "pnlCatalogoHeader";
            pnlCatalogoHeader.RowCount = 1;
            pnlCatalogoHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlCatalogoHeader.Size = new Size(900, 28);
            pnlCatalogoHeader.TabIndex = 0;
            // 
            // lblCatalogoTitulo
            // 
            lblCatalogoTitulo.Dock = DockStyle.Fill;
            lblCatalogoTitulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCatalogoTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblCatalogoTitulo.Location = new Point(0, 0);
            lblCatalogoTitulo.Margin = new Padding(0);
            lblCatalogoTitulo.Name = "lblCatalogoTitulo";
            lblCatalogoTitulo.Size = new Size(750, 28);
            lblCatalogoTitulo.TabIndex = 0;
            lblCatalogoTitulo.Text = "Catálogo de productos (clic para editar)";
            lblCatalogoTitulo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkVerInhabilitados
            // 
            chkVerInhabilitados.Anchor = AnchorStyles.Right;
            chkVerInhabilitados.AutoSize = true;
            chkVerInhabilitados.Font = new Font("Segoe UI", 9F);
            chkVerInhabilitados.ForeColor = Color.FromArgb(71, 85, 105);
            chkVerInhabilitados.Location = new Point(774, 4);
            chkVerInhabilitados.Margin = new Padding(0);
            chkVerInhabilitados.Name = "chkVerInhabilitados";
            chkVerInhabilitados.Size = new Size(112, 19);
            chkVerInhabilitados.TabIndex = 1;
            chkVerInhabilitados.Text = "Ver inhabilitados";
            chkVerInhabilitados.UseVisualStyleBackColor = true;
            chkVerInhabilitados.CheckedChanged += chkVerInhabilitados_CheckedChanged;
            // 
            // dgvCatalogo
            // 
            dgvCatalogo.AllowUserToAddRows = false;
            dgvCatalogo.AllowUserToDeleteRows = false;
            dgvCatalogo.BackgroundColor = Color.White;
            dgvCatalogo.BorderStyle = BorderStyle.None;
            dgvCatalogo.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCatalogo.ColumnHeadersHeight = 36;
            dgvCatalogo.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCatalogo.Columns.AddRange(new DataGridViewColumn[] { IdCatalogo, NombreCatalogo, CategoriaCatalogo, PrecioCatalogo, StockCatalogo, ControlaCatalogo });
            dgvCatalogo.Dock = DockStyle.Fill;
            dgvCatalogo.EnableHeadersVisualStyles = false;
            dgvCatalogo.GridColor = Color.FromArgb(229, 231, 235);
            dgvCatalogo.Location = new Point(0, 30);
            dgvCatalogo.Margin = new Padding(0, 6, 0, 0);
            dgvCatalogo.Name = "dgvCatalogo";
            dgvCatalogo.ReadOnly = true;
            dgvCatalogo.RowHeadersVisible = false;
            dgvCatalogo.RowTemplate.Height = 36;
            dgvCatalogo.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCatalogo.Size = new Size(900, 343);
            dgvCatalogo.TabIndex = 1;
            dgvCatalogo.CellClick += dgvCatalogo_CellClick;
            // 
            // IdCatalogo
            // 
            IdCatalogo.DataPropertyName = "Id";
            IdCatalogo.HeaderText = "Id";
            IdCatalogo.Name = "Id";
            IdCatalogo.ReadOnly = true;
            IdCatalogo.Visible = false;
            // 
            // NombreCatalogo
            // 
            NombreCatalogo.DataPropertyName = "Nombre";
            NombreCatalogo.FillWeight = 40F;
            NombreCatalogo.HeaderText = "Nombre";
            NombreCatalogo.MinimumWidth = 150;
            NombreCatalogo.Name = "Nombre";
            NombreCatalogo.ReadOnly = true;
            // 
            // CategoriaCatalogo
            // 
            CategoriaCatalogo.DataPropertyName = "Categoria";
            CategoriaCatalogo.FillWeight = 24F;
            CategoriaCatalogo.HeaderText = "Categoría";
            CategoriaCatalogo.MinimumWidth = 110;
            CategoriaCatalogo.Name = "Categoria";
            CategoriaCatalogo.ReadOnly = true;
            // 
            // PrecioCatalogo
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle7.Format = "RD$ #,##0.00";
            PrecioCatalogo.DataPropertyName = "Precio";
            PrecioCatalogo.DefaultCellStyle = dataGridViewCellStyle7;
            PrecioCatalogo.FillWeight = 18F;
            PrecioCatalogo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            PrecioCatalogo.HeaderText = "Precio";
            PrecioCatalogo.MinimumWidth = 100;
            PrecioCatalogo.Name = "Precio";
            PrecioCatalogo.ReadOnly = true;
            // 
            // StockCatalogo
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleCenter;
            StockCatalogo.DataPropertyName = "Stock";
            StockCatalogo.DefaultCellStyle = dataGridViewCellStyle8;
            StockCatalogo.FillWeight = 10F;
            StockCatalogo.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            StockCatalogo.HeaderText = "Stock";
            StockCatalogo.MinimumWidth = 60;
            StockCatalogo.Name = "Stock";
            StockCatalogo.ReadOnly = true;
            // 
            // ControlaCatalogo
            // 
            ControlaCatalogo.DataPropertyName = "ControlaStock";
            ControlaCatalogo.FillWeight = 1F;
            ControlaCatalogo.HeaderText = "ControlaStock";
            ControlaCatalogo.MinimumWidth = 2;
            ControlaCatalogo.Name = "ControlaStock";
            ControlaCatalogo.ReadOnly = true;
            ControlaCatalogo.Visible = false;
            // 
            // pnlCategoriasGestion
            // 
            pnlCategoriasGestion.BackColor = Color.White;
            pnlCategoriasGestion.Controls.Add(tlpCategoriasContenido);
            pnlCategoriasGestion.Dock = DockStyle.Fill;
            pnlCategoriasGestion.Location = new Point(0, 413);
            pnlCategoriasGestion.Margin = new Padding(0, 8, 0, 0);
            pnlCategoriasGestion.Name = "pnlCategoriasGestion";
            pnlCategoriasGestion.Padding = new Padding(12);
            pnlCategoriasGestion.Size = new Size(924, 221);
            pnlCategoriasGestion.TabIndex = 1;
            // 
            // tlpCategoriasContenido
            // 
            tlpCategoriasContenido.BackColor = Color.White;
            tlpCategoriasContenido.ColumnCount = 1;
            tlpCategoriasContenido.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCategoriasContenido.Controls.Add(pnlCategoriasHeader, 0, 0);
            tlpCategoriasContenido.Controls.Add(tlpCatGestion, 0, 1);
            tlpCategoriasContenido.Dock = DockStyle.Fill;
            tlpCategoriasContenido.Location = new Point(12, 12);
            tlpCategoriasContenido.Margin = new Padding(0);
            tlpCategoriasContenido.Name = "tlpCategoriasContenido";
            tlpCategoriasContenido.RowCount = 2;
            tlpCategoriasContenido.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            tlpCategoriasContenido.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCategoriasContenido.Size = new Size(900, 197);
            tlpCategoriasContenido.TabIndex = 0;
            // 
            // pnlCategoriasHeader
            // 
            pnlCategoriasHeader.BackColor = Color.White;
            pnlCategoriasHeader.ColumnCount = 2;
            pnlCategoriasHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlCategoriasHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            pnlCategoriasHeader.Controls.Add(label2, 0, 0);
            pnlCategoriasHeader.Controls.Add(chkVerInhabilitadas, 1, 0);
            pnlCategoriasHeader.Dock = DockStyle.Fill;
            pnlCategoriasHeader.Location = new Point(0, 0);
            pnlCategoriasHeader.Margin = new Padding(0);
            pnlCategoriasHeader.Name = "pnlCategoriasHeader";
            pnlCategoriasHeader.RowCount = 1;
            pnlCategoriasHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            pnlCategoriasHeader.Size = new Size(900, 28);
            pnlCategoriasHeader.TabIndex = 0;
            // 
            // label2
            // 
            label2.Dock = DockStyle.Fill;
            label2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(15, 23, 42);
            label2.Location = new Point(0, 0);
            label2.Margin = new Padding(0, 0, 0, 4);
            label2.Name = "label2";
            label2.Size = new Size(750, 28);
            label2.TabIndex = 0;
            label2.Text = "Categorías Existentes";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // chkVerInhabilitadas
            // 
            chkVerInhabilitadas.Anchor = AnchorStyles.Right;
            chkVerInhabilitadas.AutoSize = true;
            chkVerInhabilitadas.Font = new Font("Segoe UI", 9F);
            chkVerInhabilitadas.ForeColor = Color.FromArgb(71, 85, 105);
            chkVerInhabilitadas.Location = new Point(768, 4);
            chkVerInhabilitadas.Margin = new Padding(0);
            chkVerInhabilitadas.Name = "chkVerInhabilitadas";
            chkVerInhabilitadas.Size = new Size(118, 19);
            chkVerInhabilitadas.TabIndex = 1;
            chkVerInhabilitadas.Text = "Ver inhabilitadas";
            chkVerInhabilitadas.UseVisualStyleBackColor = true;
            chkVerInhabilitadas.CheckedChanged += chkVerInhabilitadas_CheckedChanged;
            // 
            // tlpCatGestion
            // 
            tlpCatGestion.BackColor = Color.White;
            tlpCatGestion.ColumnCount = 2;
            tlpCatGestion.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatGestion.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 200F));
            tlpCatGestion.Controls.Add(lstCategorias, 0, 0);
            tlpCatGestion.Controls.Add(tlpCatBotones, 1, 0);
            tlpCatGestion.Dock = DockStyle.Fill;
            tlpCatGestion.Location = new Point(0, 30);
            tlpCatGestion.Margin = new Padding(0, 6, 0, 0);
            tlpCatGestion.Name = "tlpCatGestion";
            tlpCatGestion.RowCount = 1;
            tlpCatGestion.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatGestion.Size = new Size(900, 167);
            tlpCatGestion.TabIndex = 1;
            // 
            // lstCategorias
            // 
            lstCategorias.BackColor = Color.White;
            lstCategorias.BorderStyle = BorderStyle.None;
            lstCategorias.Dock = DockStyle.Fill;
            lstCategorias.Font = new Font("Segoe UI", 10F);
            lstCategorias.FormattingEnabled = true;
            lstCategorias.IntegralHeight = false;
            lstCategorias.ItemHeight = 17;
            lstCategorias.Location = new Point(0, 0);
            lstCategorias.Margin = new Padding(0, 0, 8, 0);
            lstCategorias.Name = "lstCategorias";
            lstCategorias.Size = new Size(692, 167);
            lstCategorias.TabIndex = 1;
            lstCategorias.SelectedIndexChanged += lstCategorias_SelectedIndexChanged;
            // 
            // tlpCatBotones
            // 
            tlpCatBotones.BackColor = Color.White;
            tlpCatBotones.ColumnCount = 1;
            tlpCatBotones.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatBotones.Controls.Add(btnAgregarCategoria, 0, 0);
            tlpCatBotones.Controls.Add(btnAgregarCategoria, 0, 0);
            tlpCatBotones.Controls.Add(btnInhabilitarCategoria, 0, 1);
            tlpCatBotones.Dock = DockStyle.Fill;
            tlpCatBotones.Location = new Point(700, 0);
            tlpCatBotones.Margin = new Padding(0);
            tlpCatBotones.Name = "tlpCatBotones";
            tlpCatBotones.RowCount = 3;
            tlpCatBotones.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpCatBotones.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCatBotones.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpCatBotones.Size = new Size(200, 167);
            tlpCatBotones.TabIndex = 2;
            // 
            // btnAgregarCategoria
            // 
            btnAgregarCategoria.BackColor = Color.FromArgb(37, 99, 235);
            btnAgregarCategoria.Cursor = Cursors.Hand;
            btnAgregarCategoria.Dock = DockStyle.Fill;
            btnAgregarCategoria.FlatAppearance.BorderSize = 0;
            btnAgregarCategoria.FlatStyle = FlatStyle.Flat;
            btnAgregarCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAgregarCategoria.ForeColor = Color.White;
            btnAgregarCategoria.Location = new Point(0, 0);
            btnAgregarCategoria.Margin = new Padding(0);
            btnAgregarCategoria.Name = "btnAgregarCategoria";
            btnAgregarCategoria.Size = new Size(200, 38);
            btnAgregarCategoria.TabIndex = 2;
            btnAgregarCategoria.Text = "Agregar Categoría";
            btnAgregarCategoria.UseVisualStyleBackColor = false;
            btnAgregarCategoria.Click += btnAgregarCategoria_Click;
            // 
            // btnInhabilitarCategoria
            // 
            btnInhabilitarCategoria.BackColor = Color.FromArgb(220, 38, 38);
            btnInhabilitarCategoria.Cursor = Cursors.Hand;
            btnInhabilitarCategoria.Dock = DockStyle.Fill;
            btnInhabilitarCategoria.Enabled = false;
            btnInhabilitarCategoria.FlatAppearance.BorderSize = 0;
            btnInhabilitarCategoria.FlatStyle = FlatStyle.Flat;
            btnInhabilitarCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInhabilitarCategoria.ForeColor = Color.White;
            btnInhabilitarCategoria.Location = new Point(0, 44);
            btnInhabilitarCategoria.Margin = new Padding(0, 6, 0, 0);
            btnInhabilitarCategoria.Name = "btnInhabilitarCategoria";
            btnInhabilitarCategoria.Size = new Size(200, 34);
            btnInhabilitarCategoria.TabIndex = 3;
            btnInhabilitarCategoria.Text = "Inhabilitar Categoría";
            btnInhabilitarCategoria.UseVisualStyleBackColor = false;
            btnInhabilitarCategoria.Click += btnInhabilitarCategoria_Click;
            // 
            // Form1
            // 
            AccessibleRole = AccessibleRole.None;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 249);
            ClientSize = new Size(1280, 720);
            Controls.Add(tabControl1);
            MinimumSize = new Size(1024, 640);
            Name = "Form1";
            Padding = new Padding(12);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Fast Food - Sistema de Inventario y Ventas";
            Load += Form1_Load;
            tabControl1.ResumeLayout(false);
            tabPuntoVenta.ResumeLayout(false);
            tlpVenta.ResumeLayout(false);
            pnlCategorias.ResumeLayout(false);
            tlpCategorias.ResumeLayout(false);
            pnlProductos.ResumeLayout(false);
            tlpProductos.ResumeLayout(false);
            tlpBusqueda.ResumeLayout(false);
            tlpBusqueda.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            pnlCobro.ResumeLayout(false);
            tlpCobro.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCarrito).EndInit();
            pnlTotal.ResumeLayout(false);
            tlpReportes.ResumeLayout(false);
            tabInventario.ResumeLayout(false);
            tlpInventario.ResumeLayout(false);
            pnlFormularioProducto.ResumeLayout(false);
            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            tlpCatalogo.ResumeLayout(false);
            pnlCatalogo.ResumeLayout(false);
            tlpCatalogoContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCatalogo).EndInit();
            pnlCategoriasGestion.ResumeLayout(false);
            tlpCategoriasContenido.ResumeLayout(false);
            tlpCatGestion.ResumeLayout(false);
            tlpCatBotones.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)numStock).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabPuntoVenta;
        private TabPage tabInventario;
        private TableLayoutPanel tlpVenta;
        private Panel pnlCategorias;
        private TableLayoutPanel tlpCategorias;
        private Label lblCategoriasTitulo;
        private Button btnTodos;
        private ListBox lstFiltroCategorias;
        private Panel pnlProductos;
        private TableLayoutPanel tlpProductos;
        private Label lblProductosTitulo;
        private TableLayoutPanel tlpBusqueda;
        private TextBox txtBuscar;
        private Button btnLimpiarBusqueda;
        private DataGridView dgvProductos;
        private DataGridViewTextBoxColumn Id;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Categoria;
        private DataGridViewTextBoxColumn Precio;
        private DataGridViewTextBoxColumn Stock;
        private DataGridViewTextBoxColumn ControlaStock;
        private DataGridViewButtonColumn btnAgregarCol;
        private Panel pnlCobro;
        private TableLayoutPanel tlpCobro;
        private Label lblCarritoTitulo;
        private DataGridView dgvCarrito;
        private DataGridViewTextBoxColumn ProductoId;
        private DataGridViewTextBoxColumn Producto;
        private DataGridViewTextBoxColumn PrecioCarrito;
        private DataGridViewTextBoxColumn Cantidad;
        private DataGridViewTextBoxColumn Subtotal;
        private DataGridViewButtonColumn btnEliminarCol;
        private Panel pnlTotal;
        private Label lblTotal;
        private TableLayoutPanel tlpPago;
        private ComboBox cmbMetodoPago;
        private TextBox txtMontoRecibido;
        private Label lblHintEfectivo;
        private Label lblDevuelta;
        private Button btnCobrar;
        private Button btnVaciarCarrito;
        private Label lblreporte;
        private TableLayoutPanel tlpReportes;
        private Button btnReporteDiario;
        private Button btnHistorial;
        private TableLayoutPanel tlpInventario;
        private Panel pnlFormularioProducto;
        private TableLayoutPanel tlpForm;
        private Label lblFormularioTitulo;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label label1;
        private ComboBox cmbCategoriasRegistro;
        private Label lblPrecio;
        private TextBox txtPrecio;
        private Label lblStock;
        private NumericUpDown numStock;
        private Button btnGuardar;
        private Button btnActualizar;
        private Button Limpiar;
        private Button btnInhabilitar;
        private CheckBox chkControlaStock;
        private TableLayoutPanel tlpCatalogo;
        private Panel pnlCatalogo;
        private TableLayoutPanel tlpCatalogoContenido;
        private TableLayoutPanel pnlCatalogoHeader;
        private Label lblCatalogoTitulo;
        private CheckBox chkVerInhabilitados;
        private DataGridView dgvCatalogo;
        private DataGridViewTextBoxColumn IdCatalogo;
        private DataGridViewTextBoxColumn NombreCatalogo;
        private DataGridViewTextBoxColumn CategoriaCatalogo;
        private DataGridViewTextBoxColumn PrecioCatalogo;
        private DataGridViewTextBoxColumn StockCatalogo;
        private DataGridViewTextBoxColumn ControlaCatalogo;
        private Panel pnlCategoriasGestion;
        private TableLayoutPanel tlpCategoriasContenido;
        private TableLayoutPanel pnlCategoriasHeader;
        private Label label2;
        private CheckBox chkVerInhabilitadas;
        private TableLayoutPanel tlpCatGestion;
        private ListBox lstCategorias;
        private TableLayoutPanel tlpCatBotones;
        private Button btnAgregarCategoria;
        private Button btnInhabilitarCategoria;
    }
}
