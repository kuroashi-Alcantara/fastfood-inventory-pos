namespace Sistema_simple_de_empanadas
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // --- AGREGAR ESTAS DOS LÍNEAS AQUÍ ---
            Conexion db = new Conexion();
            db.InicializarBaseDeDatos();
            // -------------------------------------

            Application.Run(new Form1());
        }
    }
}