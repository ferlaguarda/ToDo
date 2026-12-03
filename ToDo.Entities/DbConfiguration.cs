namespace ToDo.Entities
{
    public static class DbConfiguration
    {
        private static string? _cadenaConexion;

        public static string CadenaConexion
        {
            get => _cadenaConexion
                ?? throw new InvalidOperationException("La cadena de conexión no ha sido configurada.");
            set => _cadenaConexion = value;
        }
    }
}
