using Microsoft.Data.Sqlite; // La librería que instalamos por NuGet
using System;
using System.IO;

namespace Sistema_simple_de_empanadas
{
    public class Conexion
    {
        // El archivo se creará en la misma carpeta donde se ejecute el .exe
        // Esto es lo que permite que sea portable para la laptop del cliente
        private string cadenaConexion = "Data Source=empanaderia.db";

        // Método para abrir la conexión cuando necesitemos hacer una venta o registro
        public SqliteConnection ObtenerConexion()
        {
            return new SqliteConnection(cadenaConexion);
        }

        // Este método "fabrica" la base de datos si no existe
        public void InicializarBaseDeDatos()
        {
            // Verificamos si el archivo ya existe para no borrar los datos previos
            if (!File.Exists("empanaderia.db"))
            {
                using (var conexion = ObtenerConexion())
                {
                    conexion.Open();

                    // Script SQL para crear las 3 tablas con sus relaciones
                    string sql = @"
                        CREATE TABLE IF NOT EXISTS Productos (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            Nombre TEXT NOT NULL,
                            Categoria TEXT,
                            Precio DECIMAL(10,2),
                            Stock INTEGER DEFAULT 0,
                            Activo INTEGER DEFAULT 1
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
                }
            }
        }
    }
}