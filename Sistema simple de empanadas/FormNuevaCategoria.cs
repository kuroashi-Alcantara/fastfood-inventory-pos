using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_simple_de_empanadas
{
    public partial class FormNuevaCategoria : Form
    {
        public FormNuevaCategoria()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombreCat = txtNombreCat.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreCat))
            {
                MessageBox.Show("Por favor, escribe un nombre para la categoría.");
                return;
            }

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    // "OR IGNORE" evita errores si el usuario intenta crear una que ya existe
                    string sql = "INSERT OR IGNORE INTO Categorias (Nombre) VALUES (@nombre)";
                    using (var cmd = new SqliteCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombreCat);
                        cmd.ExecuteNonQuery();
                    }
                }
                // CRÍTICO: Avisamos al FormPrincipal que se guardó con éxito
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqliteException)
            {
                MessageBox.Show("No se pudo guardar la categoría. Verifica que la base de datos esté disponible.", "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception)
            {
                MessageBox.Show("Ocurrió un error inesperado al guardar la categoría.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
