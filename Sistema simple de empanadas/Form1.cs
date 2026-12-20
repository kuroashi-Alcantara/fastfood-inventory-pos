using Microsoft.Data.Sqlite;
using System.Data;

namespace Sistema_simple_de_empanadas
{
    public partial class Form1 : Form
    {
        // Esta variable recordará qué producto estamos editando
        private int idProductoSeleccionado = 0;
        public Form1()
        {
            InitializeComponent();
            CargarProductos();
            ActualizarInterfazCategorias();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // ====== EL BLINDAJE ======
            if (idProductoSeleccionado != 0)
            {
                MessageBox.Show("Estás editando un producto existente. Usa el botón 'Actualizar' para guardar los cambios, o limpia los campos para crear uno nuevo.", "Modo Edición", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; // Esto detiene el código y evita que se cree el clon
            }

            // 1. Agregamos el ComboBox a la validación inicial
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                cmbCategoriasRegistro.SelectedItem == null) // Validamos que elija una categoría
            {
                MessageBox.Show("Por favor, rellena todos los campos y elige una categoría.");
                return;
            }

            try
            {
                Conexion objetoConexion = new Conexion();
                using (var con = objetoConexion.ObtenerConexion())
                {
                    con.Open();

                    // 2. ACTUALIZAMOS EL SQL (Agregamos Categoria y el parámetro @categoria)
                    string sql = "INSERT INTO Productos (Nombre, Precio, Stock, Categoria) VALUES (@nombre, @precio, @stock, @categoria)";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);

                        decimal precio = Convert.ToDecimal(txtPrecio.Text);
                        cmd.Parameters.AddWithValue("@precio", precio);

                        cmd.Parameters.AddWithValue("@stock", 0);

                        // 3. PASAMOS LA CATEGORÍA AL SQL
                        cmd.Parameters.AddWithValue("@categoria", cmbCategoriasRegistro.Text);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Producto guardado con éxito!");

                // Limpiamos
                txtNombre.Clear();
                txtPrecio.Clear();
                cmbCategoriasRegistro.SelectedIndex = -1; // Reseteamos el combo

                CargarProductos();
            }
            catch (Exception ex)
            {
                // Este es para cualquier otro error (como problemas con la base de datos)
                MessageBox.Show("Ocurrió un error inesperado: " + ex.Message);
            }

        }


        private void dgvProductos_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            // CRÍTICA TÉCNICA: El candado ahora usa TU nombre real: "btnAgregarCol"
            if (e.RowIndex >= 0 && dgvProductos.Columns[e.ColumnIndex].Name == "btnAgregarCol")
            {
                string nombreSeleccionado = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                // Convertimos a decimal para poder hacer cálculos matemáticos
                decimal precioUnitario = Convert.ToDecimal(dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value);

                bool existe = false;

                foreach (DataGridViewRow fila in dgvCarrito.Rows)
                {
                    if (fila.IsNewRow) continue;

                    if (fila.Cells[0].Value != null && fila.Cells[0].Value.ToString() == nombreSeleccionado)
                    {
                        // 1. Aumentamos la cantidad
                        int nuevaCantidad = Convert.ToInt32(fila.Cells[2].Value) + 1;
                        fila.Cells[2].Value = nuevaCantidad;

                        // 2. RECALCULAR PRECIO (Subtotal de la fila)
                        fila.Cells[1].Value = precioUnitario * nuevaCantidad;

                        existe = true;
                        break;
                    }
                }

                if (!existe)
                {
                    // Si es nuevo, el precio es simplemente el unitario
                    dgvCarrito.Rows.Add(nombreSeleccionado, precioUnitario, 1);
                }

                ActualizarTotal();
            }
        }



        private void Form1_Load(object sender, EventArgs e)
        {
            //dgvProductos.AutoGenerateColumns = false;
        }

        private void btnCobrar_Click(object sender, EventArgs e)
        {
            // 1. Validar que haya algo que vender
            if (dgvCarrito.Rows.Count == 0)
            {
                MessageBox.Show("El carrito está vacío. Agrega una empanada primero.");
                return;
            }

            Conexion objetoConexion = new Conexion();
            using (var con = objetoConexion.ObtenerConexion())
            {
                con.Open();
                using (var transaction = con.BeginTransaction())
                {
                    try
                    {
                        // 1. Preparamos la fecha exacta de la PC (Hora de Rep. Dom.)
                        // El formato yyyy-MM-dd HH:mm:ss es el estándar que SQLite entiende mejor.
                        string fechaLocal = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

                        // 2. Insertar la Venta principal (Quitamos DateTime('now') y ponemos @fecha)
                        string sqlVenta = "INSERT INTO Ventas (Fecha, Total) VALUES (@fecha, @total); SELECT last_insert_rowid();";
                        long idVenta;

                        // Limpiamos el texto del Label para quedarnos solo con el número
                        decimal totalVenta = Convert.ToDecimal(lblTotal.Text.Replace("Total: $", ""));

                        using (var cmdVenta = new SqliteCommand(sqlVenta, con, transaction))
                        {
                            // CRÍTICA: Ahora pasamos ambos parámetros explícitamente
                            cmdVenta.Parameters.AddWithValue("@fecha", fechaLocal);
                            cmdVenta.Parameters.AddWithValue("@total", totalVenta);

                            // ExecuteScalar captura el número que genera 'last_insert_rowid()'
                            idVenta = Convert.ToInt64(cmdVenta.ExecuteScalar());
                        }

                        // 3. Insertar cada producto del carrito en el Detalle
                        // 1. El molde SQL con los nombres exactos de tus columnas en la DB
                        string sqlDetalle = "INSERT INTO DetalleVenta (VentaId, Producto, PrecioCobrado, Cantidad) VALUES (@idVenta, @prod, @prec, @cant)";

                        foreach (DataGridViewRow fila in dgvCarrito.Rows)
                        {
                            // Verificamos que la fila no sea la vacía del final (por seguridad)
                            if (fila.Cells[0].Value != null)
                            {
                                using (var cmdDetalle = new SqliteCommand(sqlDetalle, con, transaction))
                                {
                                    // 2. Vinculamos cada @parámetro con la celda correspondiente del dgvCarrito
                                    cmdDetalle.Parameters.AddWithValue("@idVenta", idVenta);

                                    // Cells[0] es la columna 'Producto', Cells[1] es 'Precio', etc.
                                    cmdDetalle.Parameters.AddWithValue("@prod", fila.Cells[0].Value.ToString());
                                    cmdDetalle.Parameters.AddWithValue("@prec", Convert.ToDecimal(fila.Cells[1].Value));
                                    cmdDetalle.Parameters.AddWithValue("@cant", Convert.ToInt32(fila.Cells[2].Value));

                                    cmdDetalle.ExecuteNonQuery();
                                }
                            }
                        }

                        transaction.Commit();
                        MessageBox.Show("¡Venta RD$ " + totalVenta + " registrada con éxito!");

                        // 4. Limpiar para la próxima venta
                        dgvCarrito.Rows.Clear();
                        lblTotal.Text = "Total: $0,00";
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();
                        MessageBox.Show("Error al procesar la venta: " + ex.Message);
                    }
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            // Verificamos que la tabla tenga datos
            if (dgvProductos.DataSource is DataTable dt)
            {
                // Filtramos la columna "Nombre" por lo que se va escribiendo
                // El '%' es para que busque en cualquier parte del nombre
                dt.DefaultView.RowFilter = string.Format("Nombre LIKE '%{0}%'", txtBuscar.Text);
            }
        }

        private void btnReporteDiario_Click(object sender, EventArgs e)
        {
            Conexion objetoConexion = new Conexion();

            // 2. Usamos ese objeto para obtener la conexión
            using (var con = objetoConexion.ObtenerConexion())
            {
                con.Open();
                // Esta consulta suma la columna Total de las ventas de HOY
                // Con 'localtime' el reporte no se "vence" a las 8:00 PM
                string sql = "SELECT SUM(Total) FROM Ventas WHERE date(Fecha) = date('now', 'localtime')";

                using (var cmd = new SqliteCommand(sql, con))
                {
                    // ExecuteScalar devuelve el primer valor de la primera columna
                    object resultado = cmd.ExecuteScalar();

                    // Si no hay ventas hoy, el resultado será DBNull
                    decimal totalHoy = resultado != DBNull.Value ? Convert.ToDecimal(resultado) : 0;

                    MessageBox.Show($"Ventas totales de hoy: RD$ {totalHoy.ToString("N2")}",
                                    "Reporte de Ventas",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information);
                }
            }
        }

        private void btnHistorial_Click(object sender, EventArgs e)
        {
            FormHistorial ventanaHistorial = new FormHistorial();
            ventanaHistorial.ShowDialog(); // ShowDialog hace que no puedan tocar la principal hasta cerrar esta
        }

        private void dgvCarrito_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvCarrito_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Validamos fila válida y que sea la columna del botón de eliminar
            if (e.RowIndex >= 0 && dgvCarrito.Columns[e.ColumnIndex].Name == "btnEliminarCol")
            {
                // 1. Obtenemos los valores actuales de las celdas
                // Asumiendo: Cells[1] = Precio/Subtotal, Cells[2] = Cantidad
                decimal subtotalActual = Convert.ToDecimal(dgvCarrito.Rows[e.RowIndex].Cells[1].Value);
                int cantidadActual = Convert.ToInt32(dgvCarrito.Rows[e.RowIndex].Cells[2].Value);

                if (cantidadActual > 1)
                {
                    // CRÍTICA TÉCNICA: Calculamos cuánto cuesta UNA sola unidad
                    decimal precioUnitario = subtotalActual / cantidadActual;

                    // Restamos la cantidad
                    int nuevaCantidad = cantidadActual - 1;
                    dgvCarrito.Rows[e.RowIndex].Cells[2].Value = nuevaCantidad;

                    // ACTUALIZACIÓN DE DINERO: El precio de la fila ahora baja
                    // Si tenías 2 jugos (80), ahora mostrará 1 jugo (40)
                    dgvCarrito.Rows[e.RowIndex].Cells[1].Value = precioUnitario * nuevaCantidad;
                }
                else
                {
                    // Si solo queda uno, eliminamos la fila completa
                    dgvCarrito.Rows.RemoveAt(e.RowIndex);
                }

                // 2. RECALCULAR EL TOTAL GENERAL (El Label de la pantalla principal)
                ActualizarTotal();
            }
        }

        private void btnAgregarCategoria_Click(object sender, EventArgs e)
        {
            // Abrimos el formulario pequeño que ya creamos
            FormNuevaCategoria frm = new FormNuevaCategoria();

            // Si el usuario guardó la categoría correctamente
            if (frm.ShowDialog() == DialogResult.OK)
            {
                // Llamamos al método que llena la Lista y el ComboBox
                ActualizarInterfazCategorias();
                MessageBox.Show("Categoría agregada con éxito.");
            }
        }

        private void lstFiltroCategorias_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Crítica: Si no hay nada seleccionado, no hacemos nada para evitar errores
            if (lstFiltroCategorias.SelectedItem == null) return;

            string categoriaSeleccionada = lstFiltroCategorias.SelectedItem.ToString();

            // Si el usuario marcó "TODOS", llamamos al método que carga todo
            if (categoriaSeleccionada == "TODOS")
            {
                CargarProductos();
            }
            else
            {
                // Si eligió una categoría específica, filtramos
                FiltrarPorCategoria(categoriaSeleccionada);
            }
        }

        private void Limpiar_Click(object sender, EventArgs e)
        {
            txtNombre.Clear();
            txtPrecio.Clear();
            cmbCategoriasRegistro.SelectedIndex = -1;

            // Apagamos el modo edición
            idProductoSeleccionado = 0;
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // 1. Validamos que el semáforo esté encendido (que sí estemos editando algo)
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz doble clic en un producto de la tabla para editarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Validamos que no dejen los cuadros de texto vacíos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) || string.IsNullOrWhiteSpace(txtPrecio.Text))
            {
                MessageBox.Show("Por favor, no dejes campos vacíos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    // 3. LA MAGIA: Hacemos UPDATE solo donde el Id coincida con nuestra memoria
                    string sql = "UPDATE Productos SET Nombre = @nom, Precio = @pre, Categoria = @cat WHERE Id = @id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nom", txtNombre.Text);
                        cmd.Parameters.AddWithValue("@pre", Convert.ToDecimal(txtPrecio.Text));
                        cmd.Parameters.AddWithValue("@cat", cmbCategoriasRegistro.Text);
                        cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("¡Producto actualizado correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. LIMPIEZA: Reutilizamos tu botón Limpiar para borrar los cuadros y apagar el Semáforo
                Limpiar_Click(sender, e);

                // 5. RECARGAR: Llenamos la tabla de productos
                CargarProductos();

                // --- LO NUEVO: BLINDAJE DEL CARRITO ---
                // 6. Vaciamos el carrito para evitar que se cobre un precio viejo
                dgvCarrito.Rows.Clear();

                // 7. Forzamos al label del total a volver a $0.00
                ActualizarTotal();
                // --------------------------------------
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al actualizar: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CargarProductos()
        {
            Conexion objetoConexion = new Conexion();
            using (var con = objetoConexion.ObtenerConexion())
            {
                con.Open();
                string sql = "SELECT Id, Nombre, Precio, Categoria, Stock FROM Productos WHERE Activo = 1";
                using (var cmd = new SqliteCommand(sql, con))
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        // Creamos una tabla temporal en memoria
                        System.Data.DataTable dt = new System.Data.DataTable();
                        dt.Load(reader);
                        // La conectamos a tu DataGridView
                        dgvProductos.DataSource = dt;

                        // 1. Quitar la fila vacía del final
                        dgvProductos.AllowUserToAddRows = false;

                        // 2. Mover la columna del botón "Vender" al final
                        dgvProductos.Columns["btnAgregarCol"].DisplayIndex = dgvProductos.ColumnCount - 1;

                        // 3. Ocultar la columna de Stock (ya que no la usamos)
                        if (dgvProductos.Columns.Contains("Stock"))
                        {
                            dgvProductos.Columns["Stock"].Visible = false;
                        }

                        // ============================================================
                        // NUEVO BLOQUE DE DISEÑO INTELIGENTE Y PROTECCIÓN DE BOTONES
                        // ============================================================

                        // 4. El ID se achica automáticamente al tamaño del número
                        if (dgvProductos.Columns.Contains("Id"))
                        {
                            dgvProductos.Columns["Id"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
                        }

                        // 5. El Nombre se vuelve elástico y toma TODO el espacio restante
                        if (dgvProductos.Columns.Contains("Nombre"))
                        {
                            dgvProductos.Columns["Nombre"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                        }

                        // 6. Precio y Categoría con tamaños fijos para que no bailen
                        if (dgvProductos.Columns.Contains("Precio")) dgvProductos.Columns["Precio"].Width = 70;
                        if (dgvProductos.Columns.Contains("Categoria")) dgvProductos.Columns["Categoria"].Width = 110;

                        // 7. ¡Escudo protector! Forzamos a tu columna de botones a mantener un buen tamaño
                        if (dgvProductos.Columns.Contains("btnAgregarCol"))
                        {
                            dgvProductos.Columns["btnAgregarCol"].Width = 90;
                        }
                    }
                }
            }
        }
        private void ActualizarTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow fila in dgvCarrito.Rows)
            {
                // Crítica: Saltamos la fila vacía de edición
                if (fila.IsNewRow) continue;

                try
                {
                    // Ahora solo nos importa la columna del Precio (Cells[1]), 
                    // porque ya contiene el subtotal correcto.
                    if (fila.Cells[1].Value != null)
                    {
                        decimal subtotalFila = Convert.ToDecimal(fila.Cells[1].Value);

                        // CRÍTICA: Simplemente sumamos, sin multiplicar de nuevo
                        total += subtotalFila;
                    }
                }
                catch (Exception ex)
                {
                    // Si algo falla, lo registramos en la consola
                    Console.WriteLine("Error en fila: " + ex.Message);
                    continue;
                }
            }
            lblTotal.Text = "Total: $" + total.ToString("N2");
        }


        private void ActualizarInterfazCategorias()
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Nombre FROM Categorias WHERE Activo = 1 ORDER BY Nombre ASC";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            // Limpiamos los controles para no duplicar nombres
                            lstFiltroCategorias.Items.Clear();
                            cmbCategoriasRegistro.Items.Clear();

                            // Agregamos la opción para volver a ver todos los productos
                            lstFiltroCategorias.Items.Add("TODOS");

                            while (reader.Read())
                            {
                                string nombre = reader["Nombre"].ToString();

                                // La categoría va al filtro (Lista)
                                lstFiltroCategorias.Items.Add(nombre);

                                // La categoría va al registro (ComboBox)
                                cmbCategoriasRegistro.Items.Add(nombre);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message);
            }
        }


        private void FiltrarPorCategoria(string cat)
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Id, Nombre, Precio, Categoria FROM Productos WHERE Categoria = @cat AND Activo = 1";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@cat", cat);
                        DataTable dt = new DataTable();
                        dt.Load(cmd.ExecuteReader());

                        // PRIMERO: Bloqueamos la generación automática
                        dgvProductos.AutoGenerateColumns = false;

                        // SEGUNDO: Asignamos los datos
                        dgvProductos.DataSource = dt;

                        // TERCERO: Refrescamos para que no queden rastros visuales
                        dgvProductos.Refresh();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al filtrar: " + ex.Message);
            }
        }

        private void dgvProductos_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // CRÍTICA TÉCNICA: Solo se activa si haces doble clic, pero NUNCA en el botón de Vender

            if (e.RowIndex >= 0 && dgvProductos.Columns[e.ColumnIndex].Name != "btnAgregarCol")
            {
                // 1. Atrapamos el ID oculto y lo guardamos en la memoria (El Semáforo)
                idProductoSeleccionado = Convert.ToInt32(dgvProductos.Rows[e.RowIndex].Cells["Id"].Value);

                // 2. Subimos los datos a los cuadros de texto
                txtNombre.Text = dgvProductos.Rows[e.RowIndex].Cells["Nombre"].Value.ToString();
                txtPrecio.Text = dgvProductos.Rows[e.RowIndex].Cells["Precio"].Value.ToString();
                cmbCategoriasRegistro.Text = dgvProductos.Rows[e.RowIndex].Cells["Categoria"].Value.ToString();

                MessageBox.Show("Modo Edición Activado.\nYa puedes modificar los datos en los cuadros de texto y presionar 'Actualizar' o 'Eliminar Producto' para borrarlo de la lista.", "Modo Edición", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnInhabilitar_Click(object sender, EventArgs e)
        {
            // 1. Validamos que haya un producto seleccionado (Usamos el mismo semáforo de editar)
            if (idProductoSeleccionado == 0)
            {
                MessageBox.Show("Primero haz doble clic en un producto de la tabla para seleccionarlo.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Pedimos confirmación (Para evitar clics accidentales)
            DialogResult respuesta = MessageBox.Show("¿Seguro que quieres dejar de vender este producto?\n\nNo se borrará del historial de ventas, pero ya no aparecerá en la caja.", "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Conexion obj = new Conexion();
                    using (var con = obj.ObtenerConexion())
                    {
                        con.Open();
                        // 3. LA MAGIA: No usamos DELETE, solo lo "apagamos" poniéndole un 0
                        string sql = "UPDATE Productos SET Activo = 0 WHERE Id = @id";

                        using (var cmd = new SqliteCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@id", idProductoSeleccionado);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("¡Producto dado de baja correctamente!", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4. Limpiamos la pantalla y recargamos la tabla
                    Limpiar_Click(sender, e);
                    CargarProductos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al inhabilitar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lstFiltroCategorias_DoubleClick(object sender, EventArgs e)
        {
            // 1. Validamos que el usuario realmente haya seleccionado algo
            if (lstFiltroCategorias.SelectedItem == null) return;

            string categoriaSeleccionada = lstFiltroCategorias.SelectedItem.ToString();

            // 2. PROTECCIÓN DEL SISTEMA: No podemos permitir que borren la opción "TODOS"
            if (categoriaSeleccionada.ToUpper() == "TODOS")
            {
                MessageBox.Show("La vista 'TODOS' es del sistema y no se puede dar de baja.", "Acción Bloqueada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 3. Pedimos confirmación al usuario para evitar accidentes
            DialogResult respuesta = MessageBox.Show($"¿Seguro que deseas dar de baja la categoría '{categoriaSeleccionada}'?\n\nNo se borrará del historial, pero ya no podrás asignársela a nuevos productos.", "Confirmar Baja", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    Conexion obj = new Conexion();
                    using (var con = obj.ObtenerConexion())
                    {
                        con.Open();
                        // 4. LA MAGIA: Borrado Lógico en la tabla de Categorias
                        string sql = "UPDATE Categorias SET Activo = 0 WHERE Nombre = @nombre";

                        using (var cmd = new SqliteCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@nombre", categoriaSeleccionada);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Categoría dada de baja correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 5. Recargar la lista
                    // IMPORTANTE: Descomenta la línea de abajo y pon el nombre real de tu método que llena la lista
                    ActualizarInterfazCategorias();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al inhabilitar la categoría: " + ex.Message, "Error Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
