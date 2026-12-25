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
        private const string ColControlaStock = "ControlaStock";
        private const string ColCarritoProductoId = "ProductoId";
        private const string ColCarritoProducto = "Producto";
        private const string ColCarritoCantidad = "Cantidad";
        private const string ColCarritoSubtotal = "Subtotal";
        private const string ColBotonAgregar = "btnAgregarCol";
        private const string ColBotonQuitar = "btnEliminarCol";
        private const string MetodoEfectivo = "Efectivo";

        private int idProductoSeleccionado = 0;
        private bool productoSeleccionadoInactivo = false;
        private bool _cargando = false;
        private DateTime ultimoClicAgregar = DateTime.MinValue;
        private DateTime ultimoClicQuitar = DateTime.MinValue;
        private const int UmbralDobleClicMs = 400;

        public Form1()
        {
            InitializeComponent();
            MinimumSize = new Size(1024, 640);
            EstilosUI.AplicarEstilos(this);
            ConfigurarColumnasGrids();
            ReiniciarPago();
            CargarProductos();
            ActualizarInterfazCategorias();
            ActualizarTotal();
            AplicarModoProducto();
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
            lstFiltroCategorias.SelectedIndex = -1;
            CargarProductos();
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
            ReiniciarPago();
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
            bool controlaStock = chkControlaStock.Checked;
            int stock = controlaStock ? (int)numStock.Value : 0;

            try
            {
                Conexion objetoConexion = new Conexion();
                using (var con = objetoConexion.ObtenerConexion())
                {
                    con.Open();
                    var existente = ObtenerProductoPorNombre(con, nombre);
                    if (existente.HasValue)
                    {
                        if (existente.Value.Activo)
                        {
                            MessageBox.Show("Ya existe un producto activo con ese nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtNombre.Focus();
                            txtNombre.SelectAll();
                            return;
                        }

                        DialogResult respuesta = MessageBox.Show(
                            "Ya existe un producto inactivo llamado '" + existente.Value.Nombre + "'.\n\n¿Deseas reactivarlo con los datos ingresados?",
                            "Producto inactivo",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        if (respuesta != DialogResult.Yes) return;

                        if (ReactivarProducto(con, existente.Value.Id, existente.Value.Nombre, categoria, precio, stock, controlaStock, false))
                        {
                            CargarProductos();
                            LimpiarFormularioProducto();
                            MessageBox.Show("Producto reactivado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        return;
                    }

                    using (var cmd = new SqliteCommand("INSERT INTO Productos (Nombre, Precio, Categoria, Activo, Stock, ControlaStock) VALUES (@nombre, @precio, @categoria, 1, @stock, @controlaStock)", con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@precio", precio);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@controlaStock", controlaStock ? 1 : 0);
                        cmd.ExecuteNonQuery();
                    }
                }

                CargarProductos();
                LimpiarFormularioProducto();
                MessageBox.Show("Producto guardado con éxito.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

            ultimoClicAgregar = DateTime.Now;
            AgregarProductoAlCarrito(dgvProductos.Rows[e.RowIndex]);
        }

        private static object? ValorCeldaPorPropiedad(DataGridViewRow fila, string propiedad)
        {
            if (fila.DataBoundItem is DataRowView vista && vista.Row.Table.Columns.Contains(propiedad))
                return vista.Row[propiedad];

            foreach (DataGridViewCell celda in fila.Cells)
            {
                if (celda.OwningColumn?.DataPropertyName == propiedad) return celda.Value;
            }
            return null;
        }

        private static int ObtenerEntero(object? valor, string nombreCampo)
        {
            if (valor == null || valor == DBNull.Value)
                throw new InvalidOperationException($"Falta el valor de '{nombreCampo}' en la fila seleccionada.");
            if (valor is int entero) return entero;
            if (valor is long largo) return Convert.ToInt32(largo, CultureInfo.InvariantCulture);
            if (int.TryParse(Convert.ToString(valor, CultureInfo.InvariantCulture), out int parseado)) return parseado;
            throw new InvalidOperationException($"El valor de '{nombreCampo}' no es válido.");
        }

        private void AgregarProductoAlCarrito(DataGridViewRow filaProducto)
        {
            try
            {
                object? valorId = ValorCeldaPorPropiedad(filaProducto, ColId);
                object? valorNombre = ValorCeldaPorPropiedad(filaProducto, ColNombre);
                object? valorPrecio = ValorCeldaPorPropiedad(filaProducto, ColPrecio);
                object? valorStock = ValorCeldaPorPropiedad(filaProducto, ColStock);
                object? valorControlaStock = ValorCeldaPorPropiedad(filaProducto, ColControlaStock);

                if (valorNombre == null || valorNombre == DBNull.Value)
                    throw new InvalidOperationException("La fila seleccionada no tiene nombre de producto.");
                string nombreSeleccionado = Convert.ToString(valorNombre, CultureInfo.CurrentCulture) ?? string.Empty;
                if (string.IsNullOrWhiteSpace(nombreSeleccionado))
                    throw new InvalidOperationException("La fila seleccionada no tiene nombre de producto.");

                if (!TryConvertirDecimal(valorPrecio, out decimal precioUnitario))
                    throw new InvalidOperationException($"El precio de '{nombreSeleccionado}' no es válido.");

                int stock = ObtenerEntero(valorStock, ColStock);
                int controlaStock = ObtenerEntero(valorControlaStock, ColControlaStock);
                if (controlaStock != 0 && controlaStock != 1)
                    throw new InvalidOperationException($"El valor de '{ColControlaStock}' no es válido.");
                if (stock < 0)
                    throw new InvalidOperationException($"El valor de '{ColStock}' no es válido.");

                int idProducto = ObtenerEntero(valorId, ColId);

                bool existe = false;
                foreach (DataGridViewRow fila in dgvCarrito.Rows)
                {
                    if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null || fila.Cells[ColCarritoCantidad].Value == null) continue;
                    if (!string.Equals(Convert.ToString(fila.Cells[ColCarritoProducto].Value, CultureInfo.CurrentCulture), nombreSeleccionado, StringComparison.OrdinalIgnoreCase)) continue;

                    int cantidadActual = Convert.ToInt32(fila.Cells[ColCarritoCantidad].Value, CultureInfo.InvariantCulture);
                    int nuevaCantidad = cantidadActual + 1;
                    fila.Cells[ColCarritoProductoId].Value = idProducto;
                    fila.Cells[ColPrecio].Value = precioUnitario;
                    fila.Cells[ColCarritoSubtotal].Value = precioUnitario * nuevaCantidad;
                    fila.Cells[ColCarritoCantidad].Value = nuevaCantidad;
                    existe = true;
                    break;
                }

                if (!existe)
                {
                    int indice = dgvCarrito.Rows.Add();
                    DataGridViewRow nuevaFila = dgvCarrito.Rows[indice];
                    nuevaFila.Cells[ColCarritoProductoId].Value = idProducto;
                    nuevaFila.Cells[ColCarritoProducto].Value = nombreSeleccionado;
                    nuevaFila.Cells[ColPrecio].Value = precioUnitario;
                    nuevaFila.Cells[ColCarritoCantidad].Value = 1;
                    nuevaFila.Cells[ColCarritoSubtotal].Value = precioUnitario;
                }
                ActualizarTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo agregar el producto al carrito.\n\nDetalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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

            string metodoPago = cmbMetodoPago.Text.Trim();
            if (string.IsNullOrWhiteSpace(metodoPago)) metodoPago = MetodoEfectivo;
            decimal montoRecibido = totalVenta;
            decimal devuelta = 0;

            if (metodoPago == MetodoEfectivo && !string.IsNullOrWhiteSpace(txtMontoRecibido.Text))
            {
                if (!TryParsePrecio(txtMontoRecibido.Text, out montoRecibido))
                {
                    MessageBox.Show("El monto recibido no es válido.", "Pago inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMontoRecibido.Focus();
                    return;
                }
                if (montoRecibido < totalVenta)
                {
                    MessageBox.Show(
                        $"Falta: {EstilosUI.FormatearMoneda(totalVenta - montoRecibido)}. El monto recibido debe ser mayor o igual al total.",
                        "Pago insuficiente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMontoRecibido.Focus();
                    return;
                }
                devuelta = montoRecibido - totalVenta;
            }

            if (!TryObtenerCantidadesCarrito(out Dictionary<int, (string Nombre, int Cantidad)> cantidades))
            {
                MessageBox.Show("No se pudo identificar alguno de los productos del carrito.", "Datos inválidos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Conexion objetoConexion = new Conexion();
            try
            {
                var estadoProductos = ConsultarEstadoStock(objetoConexion, cantidades);
                var faltantes = new List<string>();
                foreach (var producto in cantidades)
                {
                    if (!estadoProductos.TryGetValue(producto.Key, out var estado) || !estado.ControlaStock) continue;
                    if (estado.Stock < producto.Value.Cantidad)
                        faltantes.Add($"{producto.Value.Nombre} (Stock: {estado.Stock}, solicitado: {producto.Value.Cantidad})");
                }
                if (faltantes.Count > 0)
                {
                    string lista = string.Join("\n• ", faltantes);
                    DialogResult respuesta = MessageBox.Show(
                        "No hay stock suficiente para:\n\n• " + lista + "\n\n¿Deseas registrar la venta de todos modos?",
                        "Stock insuficiente", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (respuesta != DialogResult.Yes) return;
                }

                using (var con = objetoConexion.ObtenerConexion())
                {
                    con.Open();
                    using (var transaction = con.BeginTransaction())
                    {
                        try
                        {
                            string fechaLocal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
                            string sqlVenta = "INSERT INTO Ventas (Fecha, Total, MetodoPago, MontoRecibido, Devuelta) VALUES (@fecha, @total, @metodo, @recibido, @devuelta); SELECT last_insert_rowid();";
                            long idVenta;

                            using (var cmdVenta = new SqliteCommand(sqlVenta, con, transaction))
                            {
                                cmdVenta.Parameters.AddWithValue("@fecha", fechaLocal);
                                cmdVenta.Parameters.AddWithValue("@total", totalVenta);
                                cmdVenta.Parameters.AddWithValue("@metodo", metodoPago);
                                cmdVenta.Parameters.AddWithValue("@recibido", montoRecibido);
                                cmdVenta.Parameters.AddWithValue("@devuelta", devuelta);
                                idVenta = Convert.ToInt64(cmdVenta.ExecuteScalar(), CultureInfo.InvariantCulture);
                            }

                            string sqlDetalle = "INSERT INTO DetalleVenta (VentaId, Producto, PrecioCobrado, Cantidad) VALUES (@idVenta, @prod, @prec, @cant)";
                            foreach (DataGridViewRow fila in dgvCarrito.Rows)
                            {
                                if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null) continue;
                                if (!TryObtenerFilaCarrito(fila, out decimal precioUnitario, out int cantidad, out _))
                                {
                                    throw new InvalidOperationException("Datos del carrito inválidos.");
                                }

                                using (var cmdDetalle = new SqliteCommand(sqlDetalle, con, transaction))
                                {
                                    cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);
                                    cmdDetalle.Parameters.AddWithValue("@prod", fila.Cells[ColCarritoProducto].Value.ToString());
                                    cmdDetalle.Parameters.AddWithValue("@prec", precioUnitario);
                                    cmdDetalle.Parameters.AddWithValue("@cant", cantidad);
                                    cmdDetalle.ExecuteNonQuery();
                                }
                            }

                            string sqlStock = "UPDATE Productos SET Stock = CASE WHEN Stock - @cant < 0 THEN 0 ELSE Stock - @cant END WHERE Id = @id AND ControlaStock = 1";
                            foreach (var producto in cantidades)
                            {
                                if (!estadoProductos.TryGetValue(producto.Key, out var estado) || !estado.ControlaStock) continue;
                                using (var cmdStock = new SqliteCommand(sqlStock, con, transaction))
                                {
                                    cmdStock.Parameters.AddWithValue("@cant", producto.Value.Cantidad);
                                    cmdStock.Parameters.AddWithValue("@id", producto.Key);
                                    cmdStock.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                        }
                        catch
                        {
                            try { transaction.Rollback(); } catch { }
                            throw;
                        }
                    }
                }

                string resumen = $"Venta registrada con éxito.\n\nTotal: {EstilosUI.FormatearMoneda(totalVenta)}\nMétodo: {metodoPago}";
                if (metodoPago == MetodoEfectivo) resumen += $"\nDevuelta: {EstilosUI.FormatearMoneda(devuelta)}";
                MessageBox.Show(resumen, "Venta completada", MessageBoxButtons.OK, MessageBoxIcon.Information);

                dgvCarrito.Rows.Clear();
                ReiniciarPago();
                ActualizarTotal();
                CargarProductos();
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

        private bool TryObtenerCantidadesCarrito(out Dictionary<int, (string Nombre, int Cantidad)> cantidades)
        {
            cantidades = new Dictionary<int, (string, int)>();
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[ColCarritoProducto].Value == null) continue;
                if (!TryObtenerFilaCarrito(fila, out _, out int cantidad, out _)) return false;

                object? valorId = fila.Cells[ColCarritoProductoId].Value;
                if (valorId == null || valorId == DBNull.Value) return false;
                if (!int.TryParse(Convert.ToString(valorId, CultureInfo.InvariantCulture), out int id)) return false;

                string nombre = fila.Cells[ColCarritoProducto].Value.ToString() ?? string.Empty;
                if (cantidades.TryGetValue(id, out var actual))
                    cantidades[id] = (actual.Nombre, actual.Cantidad + cantidad);
                else
                    cantidades[id] = (nombre, cantidad);
            }
            return true;
        }

        private static Dictionary<int, (int Stock, bool ControlaStock)> ConsultarEstadoStock(Conexion conexion, Dictionary<int, (string Nombre, int Cantidad)> cantidades)
        {
            var estados = new Dictionary<int, (int Stock, bool ControlaStock)>();
            using (var con = conexion.ObtenerConexion())
            {
                con.Open();
                foreach (int id in cantidades.Keys)
                {
                    using (var cmd = new SqliteCommand("SELECT Stock, ControlaStock FROM Productos WHERE Id = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read()) continue;
                            int stock = reader["Stock"] == DBNull.Value ? 0 : Convert.ToInt32(reader["Stock"], CultureInfo.InvariantCulture);
                            bool controlaStock = reader["ControlaStock"] != DBNull.Value
                                && Convert.ToInt32(reader["ControlaStock"], CultureInfo.InvariantCulture) == 1;
                            estados[id] = (stock, controlaStock);
                        }
                    }
                }
            }
            return estados;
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || dgvCarrito.Columns[e.ColumnIndex].Name != ColBotonQuitar) return;
            ultimoClicQuitar = DateTime.Now;
            QuitarUnidadDelCarrito(e);
        }

        private void dgvCarrito_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if ((DateTime.Now - ultimoClicQuitar).TotalMilliseconds <= UmbralDobleClicMs) return;
            QuitarUnidadDelCarrito(e);
        }

        private void QuitarUnidadDelCarrito(DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvCarrito.Rows.Count) return;
            if (dgvCarrito.Columns[e.ColumnIndex].Name != ColBotonQuitar) return;

            try
            {
                DataGridViewRow fila = dgvCarrito.Rows[e.RowIndex];
                if (!TryObtenerFilaCarrito(fila, out decimal precioUnitario, out int cantidadActual, out _))
                    throw new InvalidOperationException("No se pudo leer la cantidad o el precio del producto en el carrito.");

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
            catch (Exception ex)
            {
                MessageBox.Show($"No se pudo quitar el producto del carrito.\n\nDetalle: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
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
            if (lstFiltroCategorias.SelectedItem == null)
            {
                CargarProductos();
                return;
            }
            string categoriaSeleccionada = lstFiltroCategorias.SelectedItem.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(categoriaSeleccionada)) CargarProductos();
            else FiltrarPorCategoria(categoriaSeleccionada);
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormularioProducto();
        }

        private void LimpiarFormularioProducto()
        {
            _cargando = true;
            try
            {
                txtNombre.Clear();
                txtPrecio.Clear();
                cmbCategoriasRegistro.SelectedIndex = -1;
                chkControlaStock.Checked = false;
                numStock.Value = 0;
                numStock.Enabled = false;
            }
            finally
            {
                _cargando = false;
            }
            idProductoSeleccionado = 0;
            productoSeleccionadoInactivo = false;
            dgvCatalogo.ClearSelection();
            dgvCatalogo.CurrentCell = null;
            AplicarModoProducto();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz clic en un producto del catálogo en la pestaña 'Inventario y Categorías' para editarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (productoSeleccionadoInactivo)
            {
                MessageBox.Show("Este producto está inhabilitado. Usa 'Reactivar Producto' si deseas volver a habilitarlo.", "Producto inhabilitado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!TryObtenerDatosProducto(out string nombre, out decimal precio, out string categoria)) return;
            bool controlaStock = chkControlaStock.Checked;
            int stock = controlaStock ? (int)numStock.Value : 0;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    var existente = ObtenerProductoPorNombre(con, nombre);
                    if (existente.HasValue && existente.Value.Id != idProductoSeleccionado)
                    {
                        if (existente.Value.Activo)
                        {
                            MessageBox.Show("Ya existe otro producto activo con ese nombre.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            txtNombre.Focus();
                            txtNombre.SelectAll();
                            return;
                        }
                        MessageBox.Show("Ya existe un producto inactivo con ese nombre. Reactívalo desde la vista de inhabilitados.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    using (var cmd = new SqliteCommand("UPDATE Productos SET Nombre = @nom, Precio = @pre, Categoria = @cat, Stock = @stock, ControlaStock = @controlaStock WHERE Id = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@nom", nombre);
                        cmd.Parameters.AddWithValue("@pre", precio);
                        cmd.Parameters.AddWithValue("@cat", categoria);
                        cmd.Parameters.AddWithValue("@stock", stock);
                        cmd.Parameters.AddWithValue("@controlaStock", controlaStock ? 1 : 0);
                        cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Producto actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormularioProducto();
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
                    string sql = "SELECT Id, Nombre, Precio, Categoria, Stock, ControlaStock FROM Productos WHERE Activo = 1";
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

                    int activoCatalogo = chkVerInhabilitados.Checked ? 0 : 1;
                    string sqlCatalogo = "SELECT Id, Nombre, Precio, Categoria, Stock, ControlaStock FROM Productos WHERE Activo = @activo ORDER BY Nombre ASC";
                    using (var cmdCatalogo = new SqliteCommand(sqlCatalogo, con))
                    {
                        cmdCatalogo.Parameters.AddWithValue("@activo", activoCatalogo);
                        using (var readerCatalogo = cmdCatalogo.ExecuteReader())
                        {
                            DataTable dtCatalogo = new DataTable();
                            dtCatalogo.Load(readerCatalogo);
                            dgvCatalogo.DataSource = dtCatalogo;
                        }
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
                ColumnaTexto(ColNombre, "Nombre", 42F, 130),
                ColumnaTexto(ColCategoria, "Categoría", 26F, 108),
                ColumnaTexto(ColPrecio, "Precio", 22F, 96, moneda: true, derecha: true),
                ColumnaTexto(ColStock, "Stock", 10F, 60, centrado: true),
                ColumnaTexto(ColControlaStock, "ControlaStock", 1F, 2),
                ColumnaBoton(ColBotonAgregar, "Acción", "Vender", 92));

            dgvCarrito.AutoGenerateColumns = false;
            dgvCarrito.Columns.Clear();
            dgvCarrito.Columns.AddRange(
                ColumnaTexto(ColCarritoProductoId, "ProductoId", 1F),
                ColumnaTexto(ColCarritoProducto, "Producto", 24F, 76),
                ColumnaTexto(ColPrecio, "Precio", 25F, 80, moneda: true, derecha: true),
                ColumnaTexto(ColCarritoCantidad, "Cantidad", 23F, 72, centrado: true),
                ColumnaTexto(ColCarritoSubtotal, "Subtotal", 25F, 80, moneda: true, derecha: true),
                ColumnaBoton(ColBotonQuitar, "Quitar", "−", 58));

            dgvCatalogo.AutoGenerateColumns = false;
            dgvCatalogo.Columns.Clear();
            dgvCatalogo.Columns.AddRange(
                ColumnaTexto(ColId, "Id", 1F),
                ColumnaTexto(ColNombre, "Nombre", 40F, 150),
                ColumnaTexto(ColCategoria, "Categoría", 24F, 110),
                ColumnaTexto(ColPrecio, "Precio", 18F, 100, moneda: true, derecha: true),
                ColumnaTexto(ColStock, "Stock", 10F, 60, centrado: true),
                ColumnaTexto(ColControlaStock, "ControlaStock", 1F, 2));

            dgvCarrito.Columns[ColCarritoProductoId].Visible = false;
            dgvProductos.Columns[ColControlaStock].Visible = false;
            dgvCatalogo.Columns[ColControlaStock].Visible = false;

            EstilosUI.AplicarGrid(dgvProductos);
            EstilosUI.AplicarGrid(dgvCarrito);
            EstilosUI.AplicarGrid(dgvCatalogo);
            ConfigurarGridProductos();
        }

        private static DataGridViewTextBoxColumn ColumnaTexto(
            string nombre, string encabezado, float fillWeight, int minimumWidth = 2, bool moneda = false, bool derecha = false, bool centrado = false)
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
            if (centrado)
            {
                columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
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
                    case ColControlaStock:
                        columna.Visible = false;
                        break;
                    case ColStock:
                        columna.Visible = true;
                        columna.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        columna.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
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
            ActualizarDevuelta();
        }

        private void MetodoPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool efectivo = cmbMetodoPago.Text.Trim() == MetodoEfectivo;
            txtMontoRecibido.Enabled = efectivo;
            if (!efectivo) txtMontoRecibido.Clear();
            ActualizarDevuelta();
        }

        private void ActualizarDevuelta(object? sender, EventArgs e)
        {
            ActualizarDevuelta();
        }

        private void ActualizarDevuelta()
        {
            lblHintEfectivo.Visible = cmbMetodoPago.Text.Trim() == MetodoEfectivo;
            if (cmbMetodoPago.Text.Trim() != MetodoEfectivo)
            {
                lblDevuelta.Text = "Devuelta: RD$ 0.00";
                lblDevuelta.ForeColor = EstilosUI.TextoSecundario;
                return;
            }

            TryObtenerTotalCarrito(out decimal total);
            string texto = txtMontoRecibido.Text.Trim();
            if (string.IsNullOrWhiteSpace(texto))
            {
                lblDevuelta.Text = "Devuelta: RD$ 0.00";
                lblDevuelta.ForeColor = EstilosUI.TextoSecundario;
                return;
            }

            if (!TryParsePrecio(texto, out decimal recibido))
            {
                lblDevuelta.Text = "Monto inválido";
                lblDevuelta.ForeColor = EstilosUI.Rojo;
                return;
            }

            if (recibido < total)
            {
                lblDevuelta.Text = "Falta: " + EstilosUI.FormatearMoneda(total - recibido);
                lblDevuelta.ForeColor = EstilosUI.Rojo;
            }
            else
            {
                lblDevuelta.Text = "Devuelta: " + EstilosUI.FormatearMoneda(recibido - total);
                lblDevuelta.ForeColor = EstilosUI.Verde;
            }
        }

        private void ReiniciarPago()
        {
            cmbMetodoPago.SelectedIndex = 0;
            txtMontoRecibido.Clear();
            txtMontoRecibido.Enabled = true;
            lblDevuelta.Text = "Devuelta: RD$ 0.00";
            lblDevuelta.ForeColor = EstilosUI.TextoSecundario;
        }

        private void ActualizarInterfazCategorias()
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    using (var cmd = new SqliteCommand("SELECT Nombre FROM Categorias WHERE Activo = 1 ORDER BY Nombre ASC", con))
                    using (var reader = cmd.ExecuteReader())
                    {
                        lstFiltroCategorias.Items.Clear();
                        cmbCategoriasRegistro.Items.Clear();
                        while (reader.Read())
                        {
                            string nombre = reader["Nombre"].ToString() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(nombre)) continue;
                            lstFiltroCategorias.Items.Add(nombre);
                            cmbCategoriasRegistro.Items.Add(nombre);
                        }
                    }

                    int activo = chkVerInhabilitadas.Checked ? 0 : 1;
                    using (var cmd = new SqliteCommand("SELECT Nombre FROM Categorias WHERE Activo = @activo ORDER BY Nombre ASC", con))
                    {
                        cmd.Parameters.AddWithValue("@activo", activo);
                        using (var reader = cmd.ExecuteReader())
                        {
                            lstCategorias.Items.Clear();
                            while (reader.Read())
                            {
                                string nombre = reader["Nombre"].ToString() ?? string.Empty;
                                if (string.IsNullOrWhiteSpace(nombre)) continue;
                                lstCategorias.Items.Add(nombre);
                            }
                        }
                    }
                }

                ActualizarEstadoBotonCategoria();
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
            if (valorId == null || valorId == DBNull.Value) return;

            _cargando = true;
            try
            {
                idProductoSeleccionado = Convert.ToInt32(valorId, CultureInfo.InvariantCulture);
                productoSeleccionadoInactivo = chkVerInhabilitados.Checked;
                txtNombre.Text = ValorCeldaPorPropiedad(fila, ColNombre)?.ToString() ?? string.Empty;
                txtPrecio.Text = Convert.ToString(ValorCeldaPorPropiedad(fila, ColPrecio), CultureInfo.CurrentCulture) ?? string.Empty;
                cmbCategoriasRegistro.Text = ValorCeldaPorPropiedad(fila, ColCategoria)?.ToString() ?? string.Empty;

                bool controlaStock = false;
                object? valorControla = ValorCeldaPorPropiedad(fila, ColControlaStock);
                if (valorControla != null && valorControla != DBNull.Value)
                    controlaStock = Convert.ToInt32(valorControla, CultureInfo.InvariantCulture) == 1;
                chkControlaStock.Checked = controlaStock;

                int stock = 0;
                object? valorStock = ValorCeldaPorPropiedad(fila, ColStock);
                if (valorStock != null && valorStock != DBNull.Value)
                    int.TryParse(Convert.ToString(valorStock, CultureInfo.InvariantCulture), out stock);
                numStock.Value = Math.Min(numStock.Maximum, Math.Max(numStock.Minimum, controlaStock ? stock : 0));
                numStock.Enabled = chkControlaStock.Checked && !productoSeleccionadoInactivo;
            }
            finally
            {
                _cargando = false;
            }

            AplicarModoProducto();
        }

        private void dgvProductos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvProductos.Rows.Count) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name == ColBotonAgregar)
            {
                if ((DateTime.Now - ultimoClicAgregar).TotalMilliseconds > UmbralDobleClicMs)
                {
                    ultimoClicAgregar = DateTime.Now;
                    AgregarProductoAlCarrito(dgvProductos.Rows[e.RowIndex]);
                }
                return;
            }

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
                MessageBox.Show("Primero haz clic en un producto del catálogo para seleccionarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (productoSeleccionadoInactivo)
            {
                ReactivarProductoSeleccionado();
                return;
            }

            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres inhabilitar este producto?\n\nNo se borrará del historial de ventas, pero ya no aparecerá en la caja.", "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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

                MessageBox.Show("Producto inhabilitado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormularioProducto();
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("inhabilitar el producto");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al inhabilitar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstCategorias_DoubleClick(object sender, EventArgs e)
        {
            DarDeBajaCategoria(lstCategorias.SelectedItem?.ToString());
        }

        private void DarDeBajaCategoria(string? categoriaSeleccionada)
        {
            if (string.IsNullOrWhiteSpace(categoriaSeleccionada)) return;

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

            if (fila.IsNewRow) return false;
            object? valorProducto = ValorCeldaPorPropiedad(fila, ColCarritoProducto);
            if (valorProducto == null || valorProducto == DBNull.Value) return false;
            if (!TryConvertirDecimal(ValorCeldaPorPropiedad(fila, ColPrecio), out precioUnitario)) return false;
            if (!int.TryParse(Convert.ToString(ValorCeldaPorPropiedad(fila, ColCarritoCantidad), CultureInfo.InvariantCulture), out cantidad) || cantidad <= 0) return false;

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


        private void chkControlaStock_CheckedChanged(object sender, EventArgs e)
        {
            if (_cargando) return;
            numStock.Enabled = chkControlaStock.Checked && !productoSeleccionadoInactivo;
            if (!chkControlaStock.Checked) numStock.Value = 0;
        }

        private void chkVerInhabilitados_CheckedChanged(object sender, EventArgs e)
        {
            LimpiarFormularioProducto();
            CargarProductos();
        }

        private void chkVerInhabilitadas_CheckedChanged(object sender, EventArgs e)
        {
            ActualizarInterfazCategorias();
        }

        private void dgvCatalogo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvCatalogo.Rows.Count) return;
            AbrirProductoParaEdicion(dgvCatalogo.Rows[e.RowIndex]);
        }

        private void lstCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            ActualizarEstadoBotonCategoria();
        }

        private void btnInhabilitarCategoria_Click(object sender, EventArgs e)
        {
            string? categoriaSeleccionada = lstCategorias.SelectedItem?.ToString();
            if (string.IsNullOrWhiteSpace(categoriaSeleccionada)) return;

            if (chkVerInhabilitadas.Checked)
            {
                ReactivarCategoria(categoriaSeleccionada);
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Seguro que deseas inhabilitar la categoría '" + categoriaSeleccionada + "'?\n\nNo se borrará del historial, pero ya no podrás asignarla a nuevos productos.",
                "Confirmar baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    using (var cmdCount = new SqliteCommand("SELECT COUNT(*) FROM Productos WHERE TRIM(lower(Categoria)) = TRIM(lower(@nombre)) AND Activo = 1", con))
                    {
                        cmdCount.Parameters.AddWithValue("@nombre", categoriaSeleccionada);
                        long activos = Convert.ToInt64(cmdCount.ExecuteScalar() ?? 0, CultureInfo.InvariantCulture);
                        if (activos > 0)
                        {
                            MessageBox.Show(
                                "No se puede inhabilitar '" + categoriaSeleccionada + "' porque tiene " + activos.ToString(CultureInfo.InvariantCulture) + " producto(s) activo(s). Inhabilita o cambia de categoría esos productos primero.",
                                "Acción no permitida", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (var cmd = new SqliteCommand("UPDATE Categorias SET Activo = 0 WHERE TRIM(lower(Nombre)) = TRIM(lower(@nombre))", con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", categoriaSeleccionada);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Categoría inhabilitada correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ActualizarInterfazCategorias();
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("inhabilitar la categoría");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al inhabilitar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ReactivarCategoria(string categoriaSeleccionada)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Deseas reactivar la categoría '" + categoriaSeleccionada + "'?",
                "Reactivar categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (respuesta != DialogResult.Yes) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                using (var cmd = new SqliteCommand("UPDATE Categorias SET Activo = 1 WHERE TRIM(lower(Nombre)) = TRIM(lower(@nombre))", con))
                {
                    cmd.Parameters.AddWithValue("@nombre", categoriaSeleccionada);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                ActualizarInterfazCategorias();
                CargarProductos();
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("reactivar la categoría");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al reactivar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ActualizarEstadoBotonCategoria()
        {
            bool haySeleccion = lstCategorias.SelectedItem != null;
            btnInhabilitarCategoria.Enabled = haySeleccion;
            btnInhabilitarCategoria.Text = chkVerInhabilitadas.Checked ? "Reactivar Categoría" : "Inhabilitar Categoría";
            if (chkVerInhabilitadas.Checked)
                EstilosUI.ActualizarPaletaBoton(btnInhabilitarCategoria, EstilosUI.Verde, Color.White);
            else
                EstilosUI.ActualizarPaletaBoton(btnInhabilitarCategoria, EstilosUI.Rojo, Color.White);
        }

        private void AplicarModoProducto()
        {
            bool haySeleccion = idProductoSeleccionado != 0;
            bool inactivo = haySeleccion && productoSeleccionadoInactivo;

            btnGuardar.Enabled = !haySeleccion;
            btnActualizar.Enabled = haySeleccion && !inactivo;
            btnInhabilitar.Enabled = haySeleccion;
            btnInhabilitar.Text = inactivo ? "Reactivar Producto" : "Inhabilitar Producto";

            txtNombre.Enabled = !inactivo;
            txtPrecio.Enabled = !inactivo;
            cmbCategoriasRegistro.Enabled = !inactivo;
            chkControlaStock.Enabled = !inactivo;
            numStock.Enabled = chkControlaStock.Checked && !inactivo;

            EstilosUI.ActualizarPaletaBoton(btnGuardar, EstilosUI.Azul, Color.White);
            EstilosUI.ActualizarPaletaBoton(btnActualizar, EstilosUI.Azul, Color.White);
            EstilosUI.ActualizarPaletaBoton(btnInhabilitar, inactivo ? EstilosUI.Verde : EstilosUI.Rojo, Color.White);
        }

        private static (int Id, string Nombre, bool Activo)? ObtenerProductoPorNombre(SqliteConnection con, string nombre)
        {
            using (var cmd = new SqliteCommand("SELECT Id, Nombre, Activo FROM Productos WHERE lower(Nombre) = lower(@nombre) LIMIT 1", con))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre.Trim());
                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.Read()) return null;
                    return (
                        Convert.ToInt32(reader["Id"], CultureInfo.InvariantCulture),
                        reader["Nombre"].ToString() ?? nombre.Trim(),
                        Convert.ToInt32(reader["Activo"], CultureInfo.InvariantCulture) == 1);
                }
            }
        }

        private static bool ReactivarProducto(
            SqliteConnection con,
            int idProducto,
            string nombreProducto,
            string categoriaProducto,
            decimal? precio = null,
            int? stock = null,
            bool? controlaStock = null,
            bool pedirConfirmacion = true)
        {
            string categoria = (categoriaProducto ?? string.Empty).Trim();
            bool categoriaInhabilitada = false;

            using (var cmdCat = new SqliteCommand(
                "SELECT Activo FROM Categorias WHERE TRIM(lower(Nombre)) = TRIM(lower(@nombre)) LIMIT 1", con))
            {
                cmdCat.Parameters.AddWithValue("@nombre", categoria);
                object? activo = cmdCat.ExecuteScalar();
                if (activo != null && activo != DBNull.Value)
                    categoriaInhabilitada = Convert.ToInt32(activo, CultureInfo.InvariantCulture) == 0;
            }

            if (categoriaInhabilitada)
            {
                DialogResult respuestaCategoria = MessageBox.Show(
                    "La categoría '" + categoria + "' está inhabilitada. ¿Deseas reactivarla también para poder reactivar '" + nombreProducto + "'?",
                    "Categoría inhabilitada", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (respuestaCategoria != DialogResult.Yes)
                {
                    MessageBox.Show(
                        "El producto '" + nombreProducto + "' permanece inhabilitado porque requiere que su categoría esté activa.",
                        "Reactivación cancelada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return false;
                }
            }
            else if (pedirConfirmacion)
            {
                DialogResult respuesta = MessageBox.Show(
                    "¿Deseas reactivar el producto '" + nombreProducto + "'?",
                    "Reactivar producto", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (respuesta != DialogResult.Yes) return false;
            }

            bool actualizarDatos = precio.HasValue && stock.HasValue && controlaStock.HasValue;
            using (var transaccion = con.BeginTransaction())
            {
                if (categoriaInhabilitada)
                {
                    using (var cmdActivarCat = new SqliteCommand(
                        "UPDATE Categorias SET Activo = 1 WHERE TRIM(lower(Nombre)) = TRIM(lower(@nombre))", con, transaccion))
                    {
                        cmdActivarCat.Parameters.AddWithValue("@nombre", categoria);
                        cmdActivarCat.ExecuteNonQuery();
                    }
                }

                string sql = actualizarDatos
                    ? "UPDATE Productos SET Nombre = @nombre, Precio = @precio, Categoria = @categoria, Stock = @stock, ControlaStock = @controlaStock, Activo = 1 WHERE Id = @id"
                    : "UPDATE Productos SET Activo = 1 WHERE Id = @id";
                using (var cmd = new SqliteCommand(sql, con, transaccion))
                {
                    cmd.Parameters.AddWithValue("@id", idProducto);
                    if (actualizarDatos)
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombreProducto);
                        cmd.Parameters.AddWithValue("@precio", precio!.Value);
                        cmd.Parameters.AddWithValue("@categoria", categoria);
                        cmd.Parameters.AddWithValue("@stock", stock!.Value);
                        cmd.Parameters.AddWithValue("@controlaStock", controlaStock!.Value ? 1 : 0);
                    }
                    cmd.ExecuteNonQuery();
                }

                transaccion.Commit();
            }
            return true;
        }

        private void ReactivarProductoSeleccionado()
        {
            if (idProductoSeleccionado == 0 || !productoSeleccionadoInactivo) return;

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string nombre = txtNombre.Text.Trim();
                    string categoria = string.Empty;
                    using (var cmdLeer = new SqliteCommand("SELECT Nombre, Categoria FROM Productos WHERE Id = @id", con))
                    {
                        cmdLeer.Parameters.AddWithValue("@id", idProductoSeleccionado);
                        using (var reader = cmdLeer.ExecuteReader())
                        {
                            if (!reader.Read()) return;
                            nombre = reader["Nombre"].ToString() ?? nombre;
                            categoria = reader["Categoria"].ToString() ?? string.Empty;
                        }
                    }

                    if (ReactivarProducto(con, idProductoSeleccionado, nombre, categoria))
                    {
                        MessageBox.Show("Producto reactivado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LimpiarFormularioProducto();
                        CargarProductos();
                    }
                }
            }
            catch (SqliteException)
            {
                MostrarErrorBaseDatos("reactivar el producto");
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error al reactivar el producto.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static void MostrarErrorBaseDatos(string accion)
        {
            MessageBox.Show($"No se pudo {accion} porque la base de datos no está disponible o está ocupada. Intenta nuevamente.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
