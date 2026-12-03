using Microsoft.Extensions.Configuration;
using ToDo.Entities;

namespace ToDo.Desktop
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            var configuration = new ConfigurationBuilder()
                .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();

            DbConfiguration.CadenaConexion = 
                configuration.GetConnectionString("ToDoConnection")
                ?? throw new InvalidOperationException("La cadena de conexión no se encuentra en el archivo de configuración.");
            ApplicationConfiguration.Initialize();
            Application.Run(new FrmLogin());
        }
    }
}