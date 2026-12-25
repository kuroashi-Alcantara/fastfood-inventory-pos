using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;

namespace Sistema_simple_de_empanadas
{
    public partial class FormHistorial : Form
    {
        public FormHistorial()
        {
            InitializeComponent();
            MinimumSize = new Size(760, 480);
            EstilosUI.AplicarEstilos(this);
        }

        private void FormHistorial_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(760, 480);
            dtpDesde.Value = DateTime.Today.AddDays(-6);
            dtpHasta.Value = DateTime.Today;
            CargarVentas();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CmbPeriodo_SelectedIndexChanged(object sender, EventArgs e)
        {
            string periodo = cmbPeriodo.Text.Trim();
            DateTime hoy = DateTime.Today;

            switch (periodo)
            {
                case "Hoy":
                    dtpDesde.Value = hoy;
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    CargarVentas();
                    break;
                case "Últimos 7 días":
                    dtpDesde.Value = hoy.AddDays(-6);
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    CargarVentas();
                    break;
                case "Este mes":
                    dtpDesde.Value = new DateTime(hoy.Year, hoy.Month, 1);
                    dtpHasta.Value = hoy;
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    CargarVentas();
                    break;
                case "Todas":
                    dtpDesde.Enabled = false;
                    dtpHasta.Enabled = false;
                    CargarVentas();
                    break;
                default:
                    dtpDesde.Enabled = true;
                    dtpHasta.Enabled = true;
                    break;
            }
        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            CargarVentas();
        }

        private void CargarVentas()
        {
            try
            {
                string? desde = null;
                string? hasta = null;
                string periodo = cmbPeriodo.Text.Trim();

                if (periodo == "Todas")
                {
                    desde = null;
                    hasta = null;
                }
                else if (dtpDesde.Value.Date > dtpHasta.Value.Date)
                {
                    MessageBox.Show("La fecha «Desde» no puede ser mayor que la fecha «Hasta».", "Rango inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                else
                {
                    desde = dtpDesde.Value.Date.ToString("yyyy-MM-dd 00:00:00", CultureInfo.InvariantCulture);
                    hasta = dtpHasta.Value.Date.ToString("yyyy-MM-dd 23:59:59", CultureInfo.InvariantCulture);
                }

                Conexion obj = new Conexion();
                DataTable dt = new DataTable();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Id, Fecha, COALESCE(MetodoPago, 'Efectivo') AS Metodo, Total FROM Ventas";
                    if (desde != null && hasta != null)
                        sql += " WHERE Fecha >= @desde AND Fecha <= @hasta";
                    sql += " ORDER BY Fecha DESC, Id DESC";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        if (desde != null && hasta != null)
                        {
                            cmd.Parameters.AddWithValue("@desde", desde);
                            cmd.Parameters.AddWithValue("@hasta", hasta);
                        }
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }

                dgvVentas.DataSource = dt;
                LimpiarDetalle();
                EstilosUI.AplicarGrid(dgvVentas);
                ConfigurarColumnasVentas();
                if (dgvVentas.Rows.Count > 0)
                {
                    dgvVentas.ClearSelection();
                    dgvVentas.Rows[0].Selected = true;
                    string? idVenta = dgvVentas.Rows[0].Cells["Id"].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(idVenta)) CargarDetalle(idVenta);
                }

                decimal totalListado = 0;
                decimal efectivo = 0, transferencia = 0, tarjeta = 0;
                foreach (DataRow fila in dt.Rows)
                {
                    if (fila["Total"] != DBNull.Value)
                        totalListado += Convert.ToDecimal(fila["Total"], CultureInfo.InvariantCulture);
                    decimal monto = fila["Total"] == DBNull.Value ? 0 : Convert.ToDecimal(fila["Total"], CultureInfo.InvariantCulture);
                    string metodo = fila["Metodo"] == DBNull.Value ? "Efectivo" : fila["Metodo"].ToString() ?? "Efectivo";
                    if (metodo == "Efectivo") efectivo += monto;
                    else if (metodo == "Transferencia") transferencia += monto;
                    else if (metodo == "Tarjeta") tarjeta += monto;
                }

                lblResumen.Text =
                    $"Ventas: {dt.Rows.Count}   |   Total: {EstilosUI.FormatearMoneda(totalListado)}" +
                    $"   |   Efectivo: {EstilosUI.FormatearMoneda(efectivo)}" +
                    $"   |   Transferencia: {EstilosUI.FormatearMoneda(transferencia)}" +
                    $"   |   Tarjeta: {EstilosUI.FormatearMoneda(tarjeta)}";
            }
            catch (SqliteException)
            {
                MessageBox.Show("No se pudieron cargar las ventas. Verifica que la base de datos esté disponible.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado al cargar las ventas.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigurarColumnasVentas()
        {
            if (dgvVentas.Columns.Contains("Id")) dgvVentas.Columns["Id"].Visible = false;
            if (dgvVentas.Columns.Contains("Fecha"))
            {
                dgvVentas.Columns["Fecha"].HeaderText = "Fecha";
                dgvVentas.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvVentas.Columns["Fecha"].FillWeight = 48F;
                dgvVentas.Columns["Fecha"].MinimumWidth = 120;
            }
            if (dgvVentas.Columns.Contains("Metodo"))
            {
                dgvVentas.Columns["Metodo"].HeaderText = "Método";
                dgvVentas.Columns["Metodo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvVentas.Columns["Metodo"].FillWeight = 22F;
                dgvVentas.Columns["Metodo"].MinimumWidth = 92;
            }
            if (dgvVentas.Columns.Contains("Total"))
            {
                dgvVentas.Columns["Total"].HeaderText = "Total";
                dgvVentas.Columns["Total"].DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                dgvVentas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvVentas.Columns["Total"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                dgvVentas.Columns["Total"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvVentas.Columns["Total"].FillWeight = 30F;
                dgvVentas.Columns["Total"].MinimumWidth = 90;
            }
        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvVentas.Rows.Count) return;

            string? idVenta = dgvVentas.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(idVenta)) return;

            CargarDetalle(idVenta);
        }

        private void LimpiarDetalle()
        {
            dgvDetalles.DataSource = null;
            lblTituloDetalle.Text = "Detalle de la venta";
            lblPagoDetalle.Text = "";
        }

        private void CargarDetalle(string idVenta)
        {
            try
            {
                Conexion obj = new Conexion();
                DataTable dt = new DataTable();
                string metodoPago = "Efectivo";
                decimal montoRecibido = 0;
                decimal devuelta = 0;
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    using (var cmdVenta = new SqliteCommand("SELECT COALESCE(MetodoPago,'Efectivo') AS MetodoPago, COALESCE(MontoRecibido,0) AS MontoRecibido, COALESCE(Devuelta,0) AS Devuelta FROM Ventas WHERE Id = @id", con))
                    {
                        cmdVenta.Parameters.AddWithValue("@id", idVenta);
                        using (var rv = cmdVenta.ExecuteReader())
                        {
                            if (rv.Read())
                            {
                                metodoPago = rv["MetodoPago"]?.ToString() ?? "Efectivo";
                                montoRecibido = rv["MontoRecibido"] == DBNull.Value ? 0 : Convert.ToDecimal(rv["MontoRecibido"], CultureInfo.InvariantCulture);
                                devuelta = rv["Devuelta"] == DBNull.Value ? 0 : Convert.ToDecimal(rv["Devuelta"], CultureInfo.InvariantCulture);
                            }
                        }
                    }

                    string sql = "SELECT Producto, PrecioCobrado, Cantidad FROM DetalleVenta WHERE VentaId = @id";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idVenta);
                        using (var reader = cmd.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }

                dt.Columns.Add("Subtotal", typeof(decimal));
                foreach (DataRow fila in dt.Rows)
                {
                    decimal precio = fila["PrecioCobrado"] == DBNull.Value
                        ? 0
                        : Convert.ToDecimal(fila["PrecioCobrado"], CultureInfo.InvariantCulture);
                    int cantidad = fila["Cantidad"] == DBNull.Value
                        ? 0
                        : Convert.ToInt32(fila["Cantidad"], CultureInfo.InvariantCulture);
                    fila["Subtotal"] = precio * cantidad;
                }

                dgvDetalles.DataSource = dt;
                lblTituloDetalle.Text = "Detalle de la venta #" + idVenta;
                if (string.Equals(metodoPago, "Efectivo", StringComparison.OrdinalIgnoreCase))
                    lblPagoDetalle.Text = "Método: Efectivo\nRecibido: " + EstilosUI.FormatearMoneda(montoRecibido) + " | Devuelta: " + EstilosUI.FormatearMoneda(devuelta);
                else
                    lblPagoDetalle.Text = "Método: " + metodoPago;
                EstilosUI.AplicarGrid(dgvDetalles);
                dgvDetalles.ScrollBars = ScrollBars.Vertical;
                if (dgvDetalles.Columns.Contains("Producto"))
                {
                    dgvDetalles.Columns["Producto"].HeaderText = "Producto";
                    dgvDetalles.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["Producto"].FillWeight = 42F;
                    dgvDetalles.Columns["Producto"].MinimumWidth = 70;
                }
                if (dgvDetalles.Columns.Contains("PrecioCobrado"))
                {
                    dgvDetalles.Columns["PrecioCobrado"].HeaderText = "Precio cobrado";
                    dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                    dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetalles.Columns["PrecioCobrado"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetalles.Columns["PrecioCobrado"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["PrecioCobrado"].FillWeight = 22F;
                    dgvDetalles.Columns["PrecioCobrado"].MinimumWidth = 70;
                }
                if (dgvDetalles.Columns.Contains("Cantidad"))
                {
                    dgvDetalles.Columns["Cantidad"].HeaderText = "Cantidad";
                    dgvDetalles.Columns["Cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetalles.Columns["Cantidad"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetalles.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["Cantidad"].FillWeight = 14F;
                    dgvDetalles.Columns["Cantidad"].MinimumWidth = 54;
                }
                if (dgvDetalles.Columns.Contains("Subtotal"))
                {
                    dgvDetalles.Columns["Subtotal"].HeaderText = "Subtotal";
                    dgvDetalles.Columns["Subtotal"].DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                    dgvDetalles.Columns["Subtotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetalles.Columns["Subtotal"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetalles.Columns["Subtotal"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["Subtotal"].FillWeight = 22F;
                    dgvDetalles.Columns["Subtotal"].MinimumWidth = 70;
                }
            }
            catch (SqliteException)
            {
                MessageBox.Show("No se pudo cargar el detalle de la venta. Verifica que la base de datos esté disponible.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado al cargar el detalle de la venta.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
