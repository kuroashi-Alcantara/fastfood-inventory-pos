using Microsoft.Data.Sqlite;
using System.Data;
using System.Drawing;
using System.Globalization;

namespace Sistema_simple_de_empanadas
{
    public partial class Form1 : Form
    {
        private const string ColId = "Id";
        private const string ColNombre = "Nombre";
        private const string ColCategoria = "Categoria";
        private const string ColPrecio = "Precio";
        private const string ColStock = "Stock";
        private const string ColCarritoProducto = "Producto";
        private const string ColCarritoCantidad = "Cantidad";
        private const string ColCarritoSubtotal = "Subtotal";
        private const string ColBotonAgregar = "btnAgregarCol";
        private const string ColBotonQuitar = "btnEliminarCol";

        private int idProductoSeleccionado = 0;

        public Form1()
        {
            InitializeComponent();
            MinimumSize = new Size(1024, 640);
            EstilosUI.AplicarEstilos(this);
            ConfigurarColumnasGrids();
            CargarProductos();
            ActualizarInterfazCategorias();
            ActualizarTotal();
        }

        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            TabControl tab = (TabControl)sender;
            bool seleccionada = (e.State & DrawItemState.Selected) != 0;
            using (Brush fondo = new SolidBrush(seleccionada ? EstilosUI.Tarjeta : EstilosUI.Fondo))
            {
                e.Graphics.FillRectangle(fondo, e.Bounds);
            }
            using (Brush acento = new SolidBrush(seleccionada ? EstilosUI.Azul : EstilosUI.Borde))
            {
                e.Graphics.FillRectangle(acento, e.Bounds.X, e.Bounds.Bottom - 3, e.Bounds.Width, 3);
            }
            using (Font fuente = EstilosUI.Fuente(10F, seleccionada ? FontStyle.Bold : FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    tab.TabPages[e.Index].Text,
                    fuente,
                    e.Bounds,
                    seleccionada ? EstilosUI.Azul : EstilosUI.TextoSecundario,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void btnTodos_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            lstFiltroCategorias.SelectedIndex = 0;
        }

        private void btnLimpiarBusqueda_Click(object sender, EventArgs e)
        {
            txtBuscar.Clear();
            txtBuscar.Focus();
        }

        private void txtBuscar_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                txtBuscar.SelectAll();
            }
        }

        private void btnVaciarCarrito_Click(object sender, EventArgs e)
        {
            if (dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito ya está vacío.", "Carrito vacío", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                $"¿Seguro que quieres vaciar el carrito? Se quitarán {dgvCarrito.Rows.Count} producto(s).",
                "Confirmar vaciado",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            dgvCarrito.Rows.Clear();
            ActualizarTotal();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado != 0)
            {
                MessageBox.Show("Estás editando un producto existente. Usa el botón 'Actualizar' para guardar los cambios, o limpia los campos para crear uno nuevo.", "Modo edición", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryObtenerDatosProducto(out string nombre, out decimal precio, out string categoria)) return;

            try
            {
                Conexion objetoConexion = new Conexion();
                using (var con = objetoConexion.ObtenerConexion())
                {
                    con.Open();
                    string sql = "INSERT INTO Productos (Nombre, Precio, Stock, Categoria) VALUES (@nombre, @precio, @stock, @categoria)";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@stock", 0);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Producto guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtNombre.Clear();
                txtPrecio.Clear();
                cmbCategoriasRegistro.SelectedIndex = -1;
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("guardar el producto");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado al guardar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvProductos.Rows.Count) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name != ColBotonAgregar) return;

            AgregarProductoAlCarrito(dgvProductos.Rows[e.RowIndex]);
        }

        private static object? ValorCeldaPorPropiedad(DataGridViewRow fila, string propiedad)
        {
            foreach (DataGridViewCell celda in fila.Cells)
            {
                if (celda.OwningColumn?.DataPropertyName == propiedad) return celda.Value;
            }
            return null;
        }

        private void AgregarProductoAlCarrito(DataGridViewRow filaProducto)
        {
            object? valorNombre = ValorCeldaPorPropiedad(filaProducto, ColNombre);
            object? valorPrecio = ValorCeldaPorPropiedad(filaProducto, ColPrecio);
            if (valorNombre == null || valorPrecio == null) return;

            string nombreSeleccionado = valorNombre.ToString() ?? string.Empty;
            if (!TryConvertirDecimal(valorPrecio, out decimal precioUnitario)) return;

            bool existe = false;
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null || fila.Cells[ColCarritoCantidad].Value == null) continue;
                if (fila.Cells[ColCarritoProducto].Value.ToString() != nombreSeleccionado) continue;

                int cantidadActual = Convert.ToInt32(fila.Cells[ColCarritoCantidad].Value, CultureInfo.InvariantCulture);
                int nuevaCantidad = cantidadActual + 1;
                fila.Cells[ColCarritoCantidad].Value = nuevaCantidad;
                fila.Cells[ColPrecio].Value = precioUnitario;
                fila.Cells[ColCarritoSubtotal].Value = precioUnitario * nuevaCantidad;
                existe = true;
                break;
            }

            if (!existe) dgvCarrito.Rows.Add(nombreSeleccionado, precioUnitario, 1, precioUnitario);
            ActualizarTotal();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(1024, 640);
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            if (!TryObtenerTotalCarrito(out decimal totalVenta) || totalVenta <= 0)
            {
                MessageBox.Show("El carrito está vacío. Agrega un producto antes de cobrar.", "Carrito vacío", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion objetoConexion = new Conexion();
            using (var con = objetoConexion.ObtenerConexion())
            {
                try
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string fechaLocal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                            string sqlVenta = "INSERT INTO Ventas (Fecha, Total) VALUES (@fecha, @total); SELECT last_insert_rowid();";
                            long idVenta;

                            using (var cmdVenta = new SqliteCommand(sqlVenta, con, transaction))
                            {
                                cmdVenta.Parameters.AddWithValue("@fecha", fechaLocal);
                                cmdVenta.Parameters.AddWithValue("@total", totalVenta);
                                idVenta = Convert.ToInt64(cmdVenta.ExecuteScalar(), CultureInfo.InvariantCulture);
                            }

                            string sqlDetalle = "INSERT INTO DetalleVenta (VentaId, Producto, PrecioCobrado, Cantidad) VALUES (@idVenta, @prod, @prec, @cant)";
                            foreach (DataGridViewRow fila in dgvCarrito.Rows)
                            {
                                if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null) continue;
                                if (!TryObtenerFilaCarrito(fila, out _, out int cantidad, out decimal subtotalFila))
                                {
                                    throw new InvalidOperationException("Datos del carrito inválidos.");
                                }

                                using (var cmdDetalle = new SqliteCommand(sqlDetalle, con, transaction))
                                {
                                    cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);
                                    cmdDetalle.Parameters.AddWithValue("@prod", fila.Cells[ColCarritoProducto].Value.ToString());
                                    cmdDetalle.Parameters.AddWithValue("@prec", subtotalFila);
                                    cmdDetalle.Parameters.AddWithValue("@cant", cantidad);
                                    cmdDetalle.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Venta registrada con éxito por " + EstilosUI.FormatearMoneda(totalVenta) + ".", "Venta completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            dgvCarrito.Rows.Clear();
                            ActualizarTotal();
                        }
                        catch
                        {
                            try { transaction.Rollback(); } catch { }
                            throw;
                        }
                    }
                }
                catch (SqliteException ex) when (ex.SqliteErrorCode == 5 || ex.SqliteErrorCode == 6)
                {
                    MessageBox.Show("La base de datos está ocupada en este momento. Intenta cobrar nuevamente en unos segundos.", "Base de datos ocupada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (SqliteException)
                {
                    MostrarErrorBaseDatos("registrar la venta");
                }
                catch (InvalidOperationException)
                {
                    MessageBox.Show("No se pudo procesar la venta porque hay datos inválidos en el carrito.", "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception)
                {
                    MessageBox.Show("Ocurrió un error inesperado al procesar la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void AplicarFiltroBusqueda()
        {
            if (dgvProductos.DataSource is not DataTable dt) return;
            string texto = txtBuscar.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = string.IsNullOrEmpty(texto) ? string.Empty : $"Nombre LIKE '%{texto}%'";
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            AplicarFiltroBusqueda();
        }

        private void btnReporteDiario_Click(object sender, EventArgs e)
        {
            try
            {
                Conexion objetoConexion = new Conexion();
                using (var con = objetoConexion.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT SUM(Total) FROM Ventas WHERE date(Fecha) = date('now', 'localtime')";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        object? resultado = cmd.ExecuteScalar();
                        decimal totalHoy = resultado != null && resultado != DBNull.Value ? Convert.ToDecimal(resultado, CultureInfo.InvariantCulture) : 0;
                        MessageBox.Show($"Ventas totales de hoy: {EstilosUI.FormatearMoneda(totalHoy)}", "Reporte de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("consultar el reporte diario");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al consultar el reporte diario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            using (FormHistorial ventanaHistorial = new FormHistorial())
            {
                ventanaHistorial.ShowDialog();
            }
        }

        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void dgvCarrito_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvCarrito.Rows.Count) return;
            if (dgvCarrito.Columns[e.ColumnIndex].Name != ColBotonQuitar) return;

            var fila = dgvCarrito.Rows[e.RowIndex];
            if (!TryObtenerFilaCarrito(fila, out decimal precioUnitario, out int cantidadActual, out _)) return;

            if (cantidadActual > 1)
            {
                int nuevaCantidad = cantidadActual - 1;
                fila.Cells[ColCarritoCantidad].Value = nuevaCantidad;
                fila.Cells[ColCarritoSubtotal].Value = precioUnitario * nuevaCantidad;
            }
            else
            {
                dgvCarrito.Rows.RemoveAt(e.RowIndex);
            }

            ActualizarTotal();
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            using (FormNuevaCategoria frm = new FormNuevaCategoria())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    ActualizarInterfazCategorias();
                    MessageBox.Show("Categoría agregada con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void lstFiltroCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstFiltroCategorias.SelectedItem == null) return;
            string categoriaSeleccionada = lstFiltroCategorias.SelectedItem.ToString() ?? string.Empty;
            if (categoriaSeleccionada == "TODOS") CargarProductos();
            else FiltrarPorCategoria(categoriaSeleccionada);
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            cmbCategoriasRegistro.SelectedIndex = -1;
            idProductoSeleccionado = 0;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz doble clic en un producto del catálogo en la pestaña 'Inventario y Categorías' para editarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryObtenerDatosProducto(out string nombre, out decimal precio, out string categoria)) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "UPDATE Productos SET Nombre = @nom, Precio = @pre, Categoria = @cat WHERE Id = @id";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nom", nombre);
                        cmd.Parameters.AddWithValue("@pre", precio);
                        cmd.Parameters.AddWithValue("@cat", categoria);
                        cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar_Click(sender, e);
                CargarProductos();
                dgvCarrito.Rows.Clear();
                ActualizarTotal();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("actualizar el producto");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado al actualizar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductos()
        {
            CargarProductosFiltrados(null);
        }

        private void FiltrarPorCategoria(string cat)
        {
            CargarProductosFiltrados(cat);
        }

        private void CargarProductosFiltrados(string? categoria)
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Id, Nombre, Precio, Categoria, Stock FROM Productos WHERE Activo = 1";
                    if (!string.IsNullOrWhiteSpace(categoria)) sql += " AND Categoria = @cat";
                    sql += " ORDER BY Nombre ASC";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        if (!string.IsNullOrWhiteSpace(categoria)) cmd.Parameters.AddWithValue("@cat", categoria);
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dgvProductos.DataSource = dt;
                        }
                    }

                    string sqlCatalogo = "SELECT Id, Nombre, Precio, Categoria, Stock FROM Productos WHERE Activo = 1 ORDER BY Nombre ASC";
                    using (var cmdCatalogo = new SqliteCommand(sqlCatalogo, con))
                    using (var readerCatalogo = cmdCatalogo.ExecuteReader())
                    {
                        DataTable dtCatalogo = new DataTable();
                        dtCatalogo.Load(readerCatalogo);
                        dgvCatalogo.DataSource = dtCatalogo;
                    }
                }

                ConfigurarGridProductos();
                AplicarFiltroBusqueda();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("cargar los productos");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al cargar los productos.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasGrids()
        {
            dgvProductos.AutoGenerateColumns = false;
            dgvProductos.Columns.Clear();
            dgvProductos.Columns.AddRange(
                ColumnaTexto(ColId, "Id", 1F),
                ColumnaTexto(ColNombre, "Nombre", 46F, 130),
                ColumnaTexto(ColCategoria, "Categoría", 28F, 108),
                ColumnaTexto(ColPrecio, "Precio", 26F, 96, moneda: true, derecha: true),
                ColumnaTexto(ColStock, "Stock", 1F),
                ColumnaBoton(ColBotonAgregar, "Acción", "Vender", 92));

            dgvCarrito.AutoGenerateColumns = false;
            dgvCarrito.Columns.Clear();
            dgvCarrito.Columns.AddRange(
                ColumnaTexto(ColCarritoProducto, "Producto", 26F, 72),
                ColumnaTexto(ColPrecio, "Precio", 25F, 88, moneda: true, derecha: true),
                ColumnaTexto(ColCarritoCantidad, "Cantidad", 18F, 68),
                ColumnaTexto(ColCarritoSubtotal, "Subtotal", 26F, 88, moneda: true, derecha: true),
                ColumnaBoton(ColBotonQuitar, "Quitar", "−", 52));

            dgvCatalogo.AutoGenerateColumns = false;
            dgvCatalogo.Columns.Clear();
            dgvCatalogo.Columns.AddRange(
                ColumnaTexto(ColId, "Id", 1F),
                ColumnaTexto(ColNombre, "Nombre", 44F, 150),
                ColumnaTexto(ColCategoria, "Categoría", 26F, 110),
                ColumnaTexto(ColPrecio, "Precio", 20F, 100, moneda: true, derecha: true),
                ColumnaTexto(ColStock, "Stock", 1F));

            EstilosUI.AplicarGrid(dgvProductos);
            EstilosUI.AplicarGrid(dgvCarrito);
            EstilosUI.AplicarGrid(dgvCatalogo);
            ConfigurarGridProductos();
        }

        private static DataGridViewTextBoxColumn ColumnaTexto(
            string nombre, string encabezado, float fillWeight, int minimumWidth = 2, bool moneda = false, bool derecha = false)
        {
            var columna = new DataGridViewTextBoxColumn
            {
                Name = nombre,
                DataPropertyName = nombre,
                HeaderText = encabezado,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = fillWeight > 0F ? fillWeight : 1F,
                MinimumWidth = minimumWidth >= 2 ? minimumWidth : 2,
                ReadOnly = true
            };
            if (moneda) columna.DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
            if (derecha)
            {
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            return columna;
        }

        private static DataGridViewButtonColumn ColumnaBoton(string nombre, string encabezado, string texto, int ancho)
        {
            return new DataGridViewButtonColumn
            {
                Name = nombre,
                HeaderText = encabezado,
                Text = texto,
                ToolTipText = nombre == ColBotonAgregar ? "Agregar al carrito" : "Restar 1 unidad o quitar del carrito",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = ancho,
                ReadOnly = true
            };
        }

        private void ConfigurarGridProductos()
        {
            CargarEstiloColumnasCatalogo(dgvProductos);
            CargarEstiloColumnasCatalogo(dgvCatalogo);
        }

        private static void CargarEstiloColumnasCatalogo(DataGridView grid)
        {
            foreach (DataGridViewColumn columna in grid.Columns)
            {
                switch (columna.DataPropertyName)
                {
                    case ColId:
                    case ColStock:
                        columna.Visible = false;
                        break;
                    case ColNombre:
                        columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        break;
                    case ColCategoria:
                        columna.HeaderText = "Categoría";
                        columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        break;
                    case ColPrecio:
                        columna.DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                        columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                        columna.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        break;
                }
            }
        }

        private void ActualizarTotal()
        {
            TryObtenerTotalCarrito(out decimal total);
            lblTotal.Text = "Total: " + EstilosUI.FormatearMoneda(total);
        }

        private void ActualizarInterfazCategorias()
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                using (var cmd = new SqliteCommand("SELECT Nombre FROM Categorias WHERE Activo = 1 ORDER BY Nombre ASC", con))
                {
                    con.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        lstFiltroCategorias.Items.Clear();
                        lstCategorias.Items.Clear();
                        cmbCategoriasRegistro.Items.Clear();
                        lstFiltroCategorias.Items.Add("TODOS");

                        while (reader.Read())
                        {
                            string nombre = reader["Nombre"].ToString() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(nombre)) continue;
                            lstFiltroCategorias.Items.Add(nombre);
                            lstCategorias.Items.Add(nombre);
                            cmbCategoriasRegistro.Items.Add(nombre);
                        }
                    }
                }
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("cargar las categorías");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al cargar las categorías.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AbrirProductoParaEdicion(DataGridViewRow fila)
        {
            object? valorId = ValorCeldaPorPropiedad(fila, ColId);
            if (valorId == null) return;

            idProductoSeleccionado = Convert.ToInt32(valorId, CultureInfo.InvariantCulture);
            txtNombre.Text = ValorCeldaPorPropiedad(fila, ColNombre)?.ToString() ?? string.Empty;
            txtPrecio.Text = Convert.ToString(ValorCeldaPorPropiedad(fila, ColPrecio), CultureInfo.CurrentCulture) ?? string.Empty;
            cmbCategoriasRegistro.Text = ValorCeldaPorPropiedad(fila, ColCategoria)?.ToString() ?? string.Empty;
        }

        private void dgvProductos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvProductos.Rows.Count) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name == ColBotonAgregar) return;

            tabControl1.SelectedTab = tabInventario;
            AbrirProductoParaEdicion(dgvProductos.Rows[e.RowIndex]);
            txtNombre.Focus();
        }

        private void dgvCatalogo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvCatalogo.Rows.Count) return;
            AbrirProductoParaEdicion(dgvCatalogo.Rows[e.RowIndex]);
            txtNombre.Focus();
        }

        private void btnInhabilitar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz doble clic en un producto del catálogo en la pestaña 'Inventario y Categorías' para seleccionarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres dejar de vender este producto?\n\nNo se borrará del historial de ventas, pero ya no aparecerá en la caja.", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                using (var cmd = new SqliteCommand("UPDATE Productos SET Activo = 0 WHERE Id = @id", con))
                {
                    cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Producto dado de baja correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Limpiar_Click(sender, e);
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("dar de baja el producto");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al dar de baja el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstFiltroCategorias_DoubleClick(object sender, EventArgs e)
        {
            DarDeBajaCategoria(lstFiltroCategorias.SelectedItem?.ToString());
        }

        private void lstCategorias_DoubleClick(object sender, EventArgs e)
        {
            DarDeBajaCategoria(lstCategorias.SelectedItem?.ToString());
        }

        private void DarDeBajaCategoria(string? categoriaSeleccionada)
        {
            if (string.IsNullOrWhiteSpace(categoriaSeleccionada)) return;

            if (categoriaSeleccionada.Equals("TODOS", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("La opción 'TODOS' es del sistema y no se puede dar de baja.", "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult respuesta = MessageBox.Show($"¿Seguro que deseas dar de baja la categoría '{categoriaSeleccionada}'?\n\nNo se borrará del historial, pero ya no podrás asignarla a nuevos productos.", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                using (var cmd = new SqliteCommand("UPDATE Categorias SET Activo = 0 WHERE Nombre = @nombre", con))
                {
                    cmd.Parameters.AddWithValue("@nombre", categoriaSeleccionada);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Categoría dada de baja correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarInterfazCategorias();
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("dar de baja la categoría");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al dar de baja la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryObtenerDatosProducto(out string nombre, out decimal precio, out string categoria)
        {
            nombre = txtNombre.Text.Trim();
            categoria = cmbCategoriasRegistro.Text.Trim();
            precio = 0;

            if (string.IsNullOrWhiteSpace(nombre))
            {
                MessageBox.Show("El nombre del producto es obligatorio.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombre.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(categoria) || cmbCategoriasRegistro.SelectedItem == null)
            {
                MessageBox.Show("Selecciona una categoría válida.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbCategoriasRegistro.Focus();
                return false;
            }

            if (!TryParsePrecio(txtPrecio.Text, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingresa un precio válido mayor que 0. Puedes usar punto o coma decimal.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecio.Focus();
                return false;
            }

            return true;
        }

        private static bool TryParsePrecio(string? texto, out decimal precio)
        {
            precio = 0;
            if (string.IsNullOrWhiteSpace(texto)) return false;

            string normalizado = texto.Trim().Replace(" ", string.Empty);
            if (normalizado.Contains(',') && normalizado.Contains('.'))
            {
                normalizado = normalizado.LastIndexOf(',') > normalizado.LastIndexOf('.')
                    ? normalizado.Replace(".", string.Empty).Replace(',', '.')
                    : normalizado.Replace(",", string.Empty);
            }
            else if (normalizado.Contains(','))
            {
                normalizado = normalizado.Replace(',', '.');
            }

            return decimal.TryParse(normalizado, NumberStyles.Number, CultureInfo.InvariantCulture, out precio);
        }

        private static bool TryConvertirDecimal(object? valor, out decimal numero)
        {
            numero = 0;
            if (valor == null) return false;
            if (valor is decimal d) { numero = d; return true; }

            string? texto = Convert.ToString(valor, CultureInfo.CurrentCulture);
            return TryParsePrecio(texto, out numero);
        }

        private static bool TryObtenerFilaCarrito(DataGridViewRow fila, out decimal precioUnitario, out int cantidad, out decimal subtotal)
        {
            precioUnitario = 0;
            cantidad = 0;
            subtotal = 0;

            if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null) return false;
            if (!TryConvertirDecimal(fila.Cells[ColPrecio].Value, out precioUnitario)) return false;
            if (!int.TryParse(Convert.ToString(fila.Cells[ColCarritoCantidad].Value, CultureInfo.InvariantCulture), out cantidad) || cantidad <= 0) return false;

            subtotal = precioUnitario * cantidad;
            return true;
        }

        private bool TryObtenerTotalCarrito(out decimal total)
        {
            total = 0;
            bool hayFilas = false;

            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null) continue;
                hayFilas = true;
                if (!TryObtenerFilaCarrito(fila, out _, out _, out decimal subtotal))
                {
                    total = 0;
                    return false;
                }
                total += subtotal;
            }

            return hayFilas;
        }

        private static void MostrarErrorBaseDatos(string accion)
        {
            MessageBox.Show($"No se pudo {accion} porque la base de datos no está disponible o está ocupada. Intenta nuevamente.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
