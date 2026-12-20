using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.Sqlite; // Para SqliteDataAdapter y SqliteCommand


namespace Sistema_simple_de_empanadas
{
    public partial class FormHistorial : Form
    {
        public FormHistorial()
        {
            InitializeComponent();
        }

        private void FormHistorial_Load(object sender, EventArgs e)
        {
            CargarVentas();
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

                            // --- INYECCIÓN DE FORMATO ---
                            // Esto pone las comas de miles y los .00 solo donde importa (Dinero)
                            if (dgvVentas.Columns.Contains("Total"))
                            {
                                dgvVentas.Columns["Total"].DefaultCellStyle.Format = "N2";
                                dgvVentas.Columns["Total"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar ventas: " + ex.Message);
            }
        }

        private void dgvVentas_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                string idVenta = dgvVentas.Rows[e.RowIndex].Cells["Id"].Value.ToString();
                CargarDetalle(idVenta);
            }
        }

        private void CargarDetalle(string idVenta)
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

                        // --- INYECCIÓN DE FORMATO ---
                        // Formateamos el precio cobrado en el detalle de la factura
                        if (dgvDetalles.Columns.Contains("PrecioCobrado"))
                        {
                            dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Format = "N2";
                            dgvDetalles.Columns["PrecioCobrado"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                        }
                    }
                }
            }
        }

       
    }
}
