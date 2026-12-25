using Microsoft.Data.Sqlite;
using System;
using System.Windows.Forms;

namespace Sistema_simple_de_empanadas
{
    public partial class FormNuevaCategoria : Form
    {
        public FormNuevaCategoria()
        {
            InitializeComponent();
            MinimumSize = new Size(360, 200);
            EstilosUI.AplicarEstilos(this);
        }

        private void FormNuevaCategoria_Load(object sender, EventArgs e)
        {
            MinimumSize = new Size(360, 200);
            txtNombreCat.Focus();
        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void txtNombreCat_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnGuardar.PerformClick();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                e.SuppressKeyPress = true;
                btnCancelar.PerformClick();
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            string nombreCat = txtNombreCat.Text.Trim();

            if (string.IsNullOrWhiteSpace(nombreCat))
            {
                MessageBox.Show("Por favor, escribe un nombre para la categoría.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreCat.Focus();
                return;
            }

            try
            {
                Conexion obj = new Conexion();
                using (var con = obj.ObtenerConexion())
                {
                    con.Open();
                    CategoriaEstado estado = ConsultarEstadoCategoria(con, nombreCat);
                    if (estado.Existe && estado.Activo)
                    {
                        MessageBox.Show($"Ya existe una categoría activa llamada '{estado.NombreReal}'.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        txtNombreCat.Focus();
                        txtNombreCat.SelectAll();
                        return;
                    }

                    if (estado.Existe && !estado.Activo)
                    {
                        DialogResult respuesta = MessageBox.Show(
                            $"Ya existe una categoría inhabilitada llamada '{estado.NombreReal}'. ¿Deseas reactivarla?",
                            "Reactivar categoría",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);
                        if (respuesta != DialogResult.Yes) return;

                        using (var cmd = new SqliteCommand("UPDATE Categorias SET Activo = 1 WHERE Id = @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", estado.Id);
                            cmd.ExecuteNonQuery();
                        }
                    }
                    else
                    {
                        using (var cmd = new SqliteCommand("INSERT INTO Categorias (Nombre, Activo) VALUES (@nombre, 1)", con))
                        {
                            cmd.Parameters.AddWithValue("@nombre", nombreCat);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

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

        private readonly struct CategoriaEstado
        {
            public CategoriaEstado(bool existe, long id, string nombreReal, bool activo)
            {
                Existe = existe;
                Id = id;
                NombreReal = nombreReal;
                Activo = activo;
            }

            public bool Existe { get; }
            public long Id { get; }
            public string NombreReal { get; }
            public bool Activo { get; }
        }

        private static CategoriaEstado ConsultarEstadoCategoria(SqliteConnection con, string nombre)
        {
            using (var cmd = new SqliteCommand("SELECT Id, Nombre, Activo FROM Categorias", con))
            using (var reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    string nombreActual = reader["Nombre"]?.ToString() ?? string.Empty;
                    if (!string.Equals(nombreActual.Trim(), nombre.Trim(), StringComparison.OrdinalIgnoreCase)) continue;
                    long id = reader["Id"] == DBNull.Value ? 0 : Convert.ToInt64(reader["Id"]);
                    bool activo = reader["Activo"] != DBNull.Value && Convert.ToInt32(reader["Activo"]) == 1;
                    return new CategoriaEstado(true, id, nombreActual, activo);
                }
            }
            return new CategoriaEstado(false, 0, nombre, false);
        }
    }
}
