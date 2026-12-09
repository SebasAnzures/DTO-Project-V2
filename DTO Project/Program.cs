namespace DTO_Project
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            try
            {
                // Corrige jugadores de versiones anteriores que quedaron "vivos" con 0 de vida (la muerte permanente es la regla)
                new DTO_Project.Datos.DataPlayer().NormalizeDeadPlayers();
            }
            catch (Exception ex)
            {
                // Si la base de datos aun no existe o no se puede leer, el programa arranca igual
                System.Diagnostics.Debug.WriteLine($"NormalizeDeadPlayers failed: {ex}");
            }
            Application.Run(new MainMenu());
        }
    }
}