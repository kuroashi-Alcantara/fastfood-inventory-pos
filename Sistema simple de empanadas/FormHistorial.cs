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
            CargarVentas();
        }

        private void btnCerrar_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void CargarVentas()
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Id, Fecha, Total FROM Ventas ORDER BY Id DESC LIMIT 100";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dgvVentas.DataSource = dt;
                        }
                    }
                }

                EstilosUI.AplicarGrid(dgvVentas);
                if (dgvVentas.Columns.Contains("Id")) dgvVentas.Columns["Id"].Visible = false;
                if (dgvVentas.Columns.Contains("Fecha"))
                {
                    dgvVentas.Columns["Fecha"].HeaderText = "Fecha";
                    dgvVentas.Columns["Fecha"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvVentas.Columns["Fecha"].FillWeight = 60F;
                }
                if (dgvVentas.Columns.Contains("Total"))
                {
                    dgvVentas.Columns["Total"].HeaderText = "Total";
                    dgvVentas.Columns["Total"].DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                    dgvVentas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvVentas.Columns["Total"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvVentas.Columns["Total"].FillWeight = 40F;
                }

                decimal totalListado = 0;
                foreach (DataRow fila in ((DataTable)dgvVentas.DataSource).Rows)
                {
                    if (fila["Total"] != DBNull.Value)
                        totalListado += Convert.ToDecimal(fila["Total"], CultureInfo.InvariantCulture);
                }
                lblResumen.Text = $"Ventas listadas: {((DataTable)dgvVentas.DataSource).Rows.Count}   |   Total: {EstilosUI.FormatearMoneda(totalListado)}";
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

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.RowIndex >= dgvVentas.Rows.Count) return;

            string? idVenta = dgvVentas.Rows[e.RowIndex].Cells["Id"].Value?.ToString();
            if (string.IsNullOrWhiteSpace(idVenta)) return;

            CargarDetalle(idVenta);
        }

        private void CargarDetalle(string idVenta)
        {
            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    string sql = "SELECT Producto, PrecioCobrado, Cantidad FROM DetalleVenta WHERE VentaId = @id";

                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", idVenta);

                        using (var reader = cmd.ExecuteReader())
                        {
                            DataTable dt = new DataTable();
                            dt.Load(reader);
                            dgvDetalles.DataSource = dt;
                        }
                    }
                }

                EstilosUI.AplicarGrid(dgvDetalles);
                if (dgvDetalles.Columns.Contains("Producto"))
                {
                    dgvDetalles.Columns["Producto"].HeaderText = "Producto";
                    dgvDetalles.Columns["Producto"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["Producto"].FillWeight = 42F;
                }
                if (dgvDetalles.Columns.Contains("PrecioCobrado"))
                {
                    dgvDetalles.Columns["PrecioCobrado"].HeaderText = "Precio cobrado";
                    dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Format = EstilosUI.FormatoMoneda;
                    dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvDetalles.Columns["PrecioCobrado"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["PrecioCobrado"].FillWeight = 34F;
                }
                if (dgvDetalles.Columns.Contains("Cantidad"))
                {
                    dgvDetalles.Columns["Cantidad"].HeaderText = "Cantidad";
                    dgvDetalles.Columns["Cantidad"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvDetalles.Columns["Cantidad"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                    dgvDetalles.Columns["Cantidad"].FillWeight = 24F;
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
