using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.IO;

namespace Sistema_simple_de_empanadas
{
    public class Conexion
    {
        private const string NombreBaseDeDatos = "empanaderia.db";

        public static readonly string RutaDirectorioBaseDeDatos = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "FastFoodPOS");

        public static readonly string RutaBaseDeDatos = Path.Combine(RutaDirectorioBaseDeDatos, NombreBaseDeDatos);

        private static readonly string cadenaConexion = CrearCadenaConexion(RutaBaseDeDatos);

        public SqliteConnection ObtenerConexion()
        {
            AsegurarDirectorioBaseDeDatos();
            return new SqliteConnection(cadenaConexion);
        }

        public void InicializarBaseDeDatos()
        {
            AsegurarDirectorioBaseDeDatos();
            MigrarBaseDeDatosAnterior();

            using (var conexion = ObtenerConexion())
            {
                conexion.Open();

                string sql = @"
                    CREATE TABLE IF NOT EXISTS Productos (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL,
                        Categoria TEXT,
                        Precio DECIMAL(10,2),
                        Stock INTEGER DEFAULT 0,
                        Activo INTEGER DEFAULT 1,
                        ControlaStock INTEGER NOT NULL DEFAULT 0
                    );

                    CREATE TABLE IF NOT EXISTS Categorias (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nombre TEXT NOT NULL UNIQUE,
                        Activo INTEGER DEFAULT 1
                    );

                    CREATE TABLE IF NOT EXISTS Ventas (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Fecha DATETIME DEFAULT CURRENT_TIMESTAMP,
                        Total DECIMAL(10,2)
                    );

                    CREATE TABLE IF NOT EXISTS DetalleVenta (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        VentaId INTEGER,
                        Producto TEXT,
                        PrecioCobrado DECIMAL,
                        Cantidad INTEGER,
                        FOREIGN KEY(VentaId) REFERENCES Ventas(Id)
                    );";

                using (var comando = new SqliteCommand(sql, conexion))
                {
                    comando.ExecuteNonQuery();
                }

                AsegurarColumna(conexion, "Productos", "Stock", "Stock INTEGER DEFAULT 0");
                bool controlaStockNuevo = AsegurarColumna(conexion, "Productos", "ControlaStock", "ControlaStock INTEGER NOT NULL DEFAULT 0");
                if (controlaStockNuevo)
                {
                    using (var actualizar = new SqliteCommand("UPDATE Productos SET ControlaStock = 1 WHERE Stock > 0;", conexion))
                    {
                        actualizar.ExecuteNonQuery();
                    }
                }
                AsegurarColumna(conexion, "Ventas", "MetodoPago", "MetodoPago TEXT NOT NULL DEFAULT 'Efectivo'");
                AsegurarColumna(conexion, "Ventas", "MontoRecibido", "MontoRecibido DECIMAL(10,2)");
                AsegurarColumna(conexion, "Ventas", "Devuelta", "Devuelta DECIMAL(10,2) DEFAULT 0");
            }
        }

        private static string CrearCadenaConexion(string ruta)
        {
            return new SqliteConnectionStringBuilder { DataSource = ruta }.ToString();
        }

        private static void AsegurarDirectorioBaseDeDatos()
        {
            Directory.CreateDirectory(RutaDirectorioBaseDeDatos);
        }

        private static void MigrarBaseDeDatosAnterior()
        {
            if (File.Exists(RutaBaseDeDatos)) return;

            string[] candidatos = { AppContext.BaseDirectory, Directory.GetCurrentDirectory() };
            var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string directorio in candidatos)
            {
                if (string.IsNullOrWhiteSpace(directorio)) continue;
                string rutaAnterior = Path.GetFullPath(Path.Combine(directorio, NombreBaseDeDatos));
                if (string.Equals(rutaAnterior, RutaBaseDeDatos, StringComparison.OrdinalIgnoreCase)) continue;
                if (!vistos.Add(rutaAnterior)) continue;
                if (!File.Exists(rutaAnterior)) continue;

                string rutaTemporal = RutaBaseDeDatos + ".migrando.tmp";
                EliminarArchivoTemporal(rutaTemporal);

                var constructorOrigen = new SqliteConnectionStringBuilder
                {
                    DataSource = rutaAnterior,
                    Mode = SqliteOpenMode.ReadWrite,
                    Pooling = false
                };
                var constructorDestino = new SqliteConnectionStringBuilder
                {
                    DataSource = rutaTemporal,
                    Mode = SqliteOpenMode.ReadWriteCreate,
                    Pooling = false
                };

                try
                {
                    using (var origen = new SqliteConnection(constructorOrigen.ToString()))
                    using (var destino = new SqliteConnection(constructorDestino.ToString()))
                    {
                        origen.Open();
                        destino.Open();
                        origen.BackupDatabase(destino);
                        origen.Close();
                        destino.Close();
                        SqliteConnection.ClearPool(destino);
                        SqliteConnection.ClearPool(origen);
                    }

                    File.Move(rutaTemporal, RutaBaseDeDatos);
                    return;
                }
                catch
                {
                    EliminarArchivoTemporal(rutaTemporal);
                    throw;
                }
            }
        }

        private static void EliminarArchivoTemporal(string rutaTemporal)
        {
            string[] rutas = { rutaTemporal, rutaTemporal + "-wal", rutaTemporal + "-shm", rutaTemporal + "-journal" };
            foreach (string ruta in rutas)
            {
                try
                {
                    if (File.Exists(ruta)) File.Delete(ruta);
                }
                catch (IOException) { }
                catch (UnauthorizedAccessException) { }
            }
        }

        private static bool AsegurarColumna(SqliteConnection conexion, string tabla, string columna, string definicion)
        {
            var existentes = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            using (var pragma = new SqliteCommand($"PRAGMA table_info({tabla});", conexion))
            using (var reader = pragma.ExecuteReader())
            {
                while (reader.Read())
                {
                    existentes.Add(reader.GetString(1));
                }
            }

            if (existentes.Contains(columna)) return false;

            using (var alter = new SqliteCommand($"ALTER TABLE {tabla} ADD COLUMN {definicion};", conexion))
            {
                alter.ExecuteNonQuery();
            }
            return true;
        }
    }
}
