using ToDo.Entities;

namespace ToDo.Persistencia
{
    internal class Constantes
    {

        internal const string CARPETA_ARCHIVOS = "C:\\Temporales\\ToDo.Files";
        internal const string ARCHIVO_CUENTAS = "cuentas";
        internal const string ARCHIVO_TAREAS = "tareas";

        internal static string CONEXION_BD = DbConfiguration.CadenaConexion;
    }
}
