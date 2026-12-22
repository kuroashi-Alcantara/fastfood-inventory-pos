using Microsoft.Data.Sqlite;
using System.Data;
using System.Globalization;

namespace Sistema_simple_de_empanadas
{
    public partial class Form1 : Form
    {
        private int idProductoSeleccionado = 0;

        public Form1()
        {
            InitializeComponent();
            CargarProductos();
            ActualizarInterfazCategorias();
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name != "btnAgregarCol") return;

            var filaProducto = dgvProductos.Rows[e.RowIndex];
            if (filaProducto.Cells["Nombre"].Value == null || filaProducto.Cells["Precio"].Value == null) return;

            string nombreSeleccionado = filaProducto.Cells["Nombre"].Value.ToString() ?? string.Empty;
            if (!TryConvertirDecimal(filaProducto.Cells["Precio"].Value, out decimal precioUnitario)) return;

            bool existe = false;
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[0].Value == null || fila.Cells[2].Value == null) continue;
                if (fila.Cells[0].Value.ToString() == nombreSeleccionado)
                {
                    int cantidadActual = Convert.ToInt32(fila.Cells[2].Value, CultureInfo.InvariantCulture);
                    int nuevaCantidad = cantidadActual + 1;
                    fila.Cells[2].Value = nuevaCantidad;
                    fila.Cells[1].Value = precioUnitario * nuevaCantidad;
                    existe = true;
                    break;
                }
            }

            if (!existe) dgvCarrito.Rows.Add(nombreSeleccionado, precioUnitario, 1);
            ActualizarTotal();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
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
                                if (fila.IsNewRow || fila.Cells[0].Value == null) continue;
                                if (!TryConvertirDecimal(fila.Cells[1].Value, out decimal precioFila) ||
                                    !int.TryParse(Convert.ToString(fila.Cells[2].Value, CultureInfo.InvariantCulture), out int cantidad) ||
                                    cantidad <= 0)
                                {
                                    throw new InvalidOperationException("Datos del carrito inválidos.");
                                }

                                using (var cmdDetalle = new SqliteCommand(sqlDetalle, con, transaction))
                                {
                                    cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);
                                    cmdDetalle.Parameters.AddWithValue("@prod", fila.Cells[0].Value.ToString());
                                    cmdDetalle.Parameters.AddWithValue("@prec", precioFila);
                                    cmdDetalle.Parameters.AddWithValue("@cant", cantidad);
                                    cmdDetalle.ExecuteNonQuery();
                                }
                            }

                            transaction.Commit();
                            MessageBox.Show("Venta registrada con éxito por RD$ " + totalVenta.ToString("N2") + ".", "Venta completada", MessageBoxButtons.OK, MessageBoxIcon.Information);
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

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            if (dgvProductos.DataSource is DataTable dt)
            {
                string texto = txtBuscar.Text.Replace("'", "''");
                dt.DefaultView.RowFilter = string.Format("Nombre LIKE '%{0}%'", texto);
            }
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
                        MessageBox.Show($"Ventas totales de hoy: RD$ {totalHoy.ToString("N2")}", "Reporte de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvCarrito.Columns[e.ColumnIndex].Name != "btnEliminarCol") return;

            var fila = dgvCarrito.Rows[e.RowIndex];
            if (!TryConvertirDecimal(fila.Cells[1].Value, out decimal subtotalActual)) return;
            if (!int.TryParse(Convert.ToString(fila.Cells[2].Value, CultureInfo.InvariantCulture), out int cantidadActual)) return;

            if (cantidadActual > 1)
            {
                decimal precioUnitario = subtotalActual / cantidadActual;
                int nuevaCantidad = cantidadActual - 1;
                fila.Cells[2].Value = nuevaCantidad;
                fila.Cells[1].Value = precioUnitario * nuevaCantidad;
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
                MessageBox.Show("Primero haz doble clic en un producto de la tabla para editarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                string? filtroBusqueda = null;
                if (dgvProductos.DataSource is DataTable dtActual && !string.IsNullOrWhiteSpace(dtActual.DefaultView.RowFilter))
                    filtroBusqueda = dtActual.DefaultView.RowFilter;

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
                            dgvProductos.AutoGenerateColumns = true;
                            dgvProductos.DataSource = dt;
                        }
                    }
                }

                ConfigurarGridProductos();

                if (string.IsNullOrWhiteSpace(categoria) && !string.IsNullOrWhiteSpace(filtroBusqueda) && dgvProductos.DataSource is DataTable dtNueva)
                    dtNueva.DefaultView.RowFilter = filtroBusqueda;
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

        private void ConfigurarGridProductos()
        {
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.ReadOnly = true;
            dgvProductos.MultiSelect = false;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            if (dgvProductos.Columns.Contains("btnAgregarCol"))
            {
                dgvProductos.Columns["btnAgregarCol"].DisplayIndex = dgvProductos.Columns.Count - 1;
                dgvProductos.Columns["btnAgregarCol"].Width = 90;
            }
            if (dgvProductos.Columns.Contains("Id")) dgvProductos.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            if (dgvProductos.Columns.Contains("Nombre")) dgvProductos.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            if (dgvProductos.Columns.Contains("Precio")) dgvProductos.Columns["Precio"].Width = 70;
            if (dgvProductos.Columns.Contains("Categoria")) dgvProductos.Columns["Categoria"].Width = 110;
            if (dgvProductos.Columns.Contains("Stock")) dgvProductos.Columns["Stock"].Visible = false;
        }

        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[1].Value == null) continue;
                if (TryConvertirDecimal(fila.Cells[1].Value, out decimal subtotalFila)) total += subtotalFila;
            }
            lblTotal.Text = "Total: $" + total.ToString("N2");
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
                        cmbCategoriasRegistro.Items.Clear();
                        lstFiltroCategorias.Items.Add("TODOS");

                        while (reader.Read())
                        {
                            string nombre = reader["Nombre"].ToString() ?? string.Empty;
                            if (string.IsNullOrWhiteSpace(nombre)) continue;
                            lstFiltroCategorias.Items.Add(nombre);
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

        private void dgvProductos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (dgvProductos.Columns[e.ColumnIndex].Name == "btnAgregarCol") return;

            var fila = dgvProductos.Rows[e.RowIndex];
            if (fila.Cells["Id"].Value == null) return;

            idProductoSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value, CultureInfo.InvariantCulture);
            txtNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? string.Empty;
            txtPrecio.Text = Convert.ToString(fila.Cells["Precio"].Value, CultureInfo.CurrentCulture) ?? string.Empty;
            cmbCategoriasRegistro.Text = fila.Cells["Categoria"].Value?.ToString() ?? string.Empty;
            MessageBox.Show("Modo edición activado. Puedes modificar los datos y presionar 'Actualizar' o 'Eliminar Producto' para darlo de baja.", "Modo edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnInhabilitar_Click(object sender, EventArgs e)
        {
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz doble clic en un producto de la tabla para seleccionarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            if (lstFiltroCategorias.SelectedItem == null) return;
            string categoriaSeleccionada = lstFiltroCategorias.SelectedItem.ToString() ?? string.Empty;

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

        private bool TryObtenerTotalCarrito(out decimal total)
        {
            total = 0;
            bool hayFilas = false;

            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                if (fila.IsNewRow || fila.Cells[1].Value == null) continue;
                hayFilas = true;
                if (!TryConvertirDecimal(fila.Cells[1].Value, out decimal subtotal))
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
