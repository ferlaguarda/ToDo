#region Using
using Microsoft.Data.SqlClient;
using ToDo.Entities;
using ToDo.Entities.Enumerados;
using ToDo.Persistencia.Interfaces; 
#endregion

namespace ToDo.Persistencia.DalDataBase
{
    public class TareaDb : ITareaPersistencia
    {
        public bool ActualizarTarea(Tarea tarea)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "UPDATE Tarea SET Nombre = @Nombre," +
                    " Descripcion = @Descripcion, " +
                    " FechaLimite = @FechaLimite," +
                    " DuracionEstimada = @DuracionEstimada, " +
                    " Prioridad = @Prioridad," +
                    " Responsable = @Responsable," +
                    " Estado = @Estado " +
                    "WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", tarea.Id);
                command.Parameters.AddWithValue("@Nombre", tarea.Nombre);
                command.Parameters.AddWithValue("@Descripcion", tarea.Descripcion);
                command.Parameters.AddWithValue("@FechaLimite", tarea.FechaLimite);
                command.Parameters.AddWithValue("@DuracionEstimada", tarea.DuracionEstimada);
                command.Parameters.AddWithValue("@Prioridad", tarea.PrioridadTarea);
                command.Parameters.AddWithValue("@Responsable", tarea.Responsable?.ToString() ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estado", tarea.EstadoTarea);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la tarea: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public Tarea? BuscarTareaPorId(int idTarea)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id, AccountId, Nombre, Descripcion, " +
                    "FechaCreacion, FechaLimite, DuracionEstimada, Prioridad," +
                    "Responsable, Estado FROM Tarea WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", idTarea);
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    Tarea tarea = new(
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetInt32(6),
                        (Prioridad)reader.GetInt32(7),
                        reader.GetDateTime(5),
                        reader.IsDBNull(8) ? null : (Guid?)reader.GetGuid(8)
                    )
                    {
                        Id = reader.GetInt32(0),
                        FechaCreacion = reader.GetDateTime(4),
                        EstadoTarea = (Estado)reader.GetInt32(9)
                    };
                    return tarea;
                }
                else
                {
                    return null;
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al buscar la tarea: {ex.Message}");
                return null;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }   

        public int CrearTarea(Tarea tarea)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "INSERT INTO Tarea (AccountId, Nombre, Descripcion, " +
                    "FechaCreacion, FechaLimite, DuracionEstimada," +
                    "Prioridad, Responsable, Estado) " +
                               "VALUES (@IdCuenta, @Nombre, @Descripcion, " +
                               "@FechaCreacion, @FechaLimite, @DuracionEstimada, " +
                               "@Prioridad, @Responsable, @Estado)";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@IdCuenta", tarea.IdCuenta);
                command.Parameters.AddWithValue("@Nombre", tarea.Nombre);
                command.Parameters.AddWithValue("@Descripcion", tarea.Descripcion);
                command.Parameters.AddWithValue("@FechaCreacion", tarea.FechaCreacion);
                command.Parameters.AddWithValue("@DuracionEstimada", tarea.DuracionEstimada);
                command.Parameters.AddWithValue("@Prioridad", tarea.PrioridadTarea);
                command.Parameters.AddWithValue("@FechaLimite", tarea.FechaLimite);
                command.Parameters.AddWithValue("@Responsable", tarea.Responsable?.Id ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estado", tarea.EstadoTarea);
                command.ExecuteNonQuery();

                command.CommandText = "SELECT MAX(Id) FROM Tarea";
                int tareaId = Convert.ToInt32(command.ExecuteScalar());
                return tareaId;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al guardar la tarea: {ex.Message}");
                return 0;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public bool EliminarTarea(Tarea tarea)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "UPDATE Tarea SET Nombre = @Nombre," +
                    " Descripcion = @Descripcion, " +
                    " FechaLimite = @FechaLimite," +
                    " DuracionEstimada = @DuracionEstimada, " +
                    " Prioridad = @Prioridad," +
                    " Responsable = @Responsable," +
                    " Estado = @Estado " +
                    "WHERE Id = @Id";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Id", tarea.Id);
                command.Parameters.AddWithValue("@Nombre", tarea.Nombre);
                command.Parameters.AddWithValue("@Descripcion", tarea.Descripcion);
                command.Parameters.AddWithValue("@FechaLimite", tarea.FechaLimite);
                command.Parameters.AddWithValue("@DuracionEstimada", tarea.DuracionEstimada);
                command.Parameters.AddWithValue("@Prioridad", tarea.PrioridadTarea);
                command.Parameters.AddWithValue("@Responsable", tarea.Responsable?.ToString() ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Estado", Estado.Cancelada);
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al actualizar la tarea: {ex.Message}");
                return false;
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<Tarea> LeerTareas()
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id, AccountId, Nombre, Descripcion, " +
                    "FechaCreacion, FechaLimite, DuracionEstimada, Prioridad," +
                    "Responsable, Estado FROM Tarea";
                SqlCommand command = new SqlCommand(query, connection);
                SqlDataReader reader = command.ExecuteReader();
                List<Tarea> tareas = new List<Tarea>();
                while (reader.Read())
                {
                    Tarea tarea = new(
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetInt32(6),
                        (Prioridad)reader.GetInt32(7),
                        reader.GetDateTime(5),
                        reader.IsDBNull(8) ? null : (Guid?)reader.GetGuid(8)
                    )
                    {
                        Id = reader.GetInt32(0),
                        FechaCreacion = reader.GetDateTime(4),
                        EstadoTarea = (Estado)reader.GetInt32(9)
                    };
                    tareas.Add(tarea);
                }
                return tareas;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al leer las tareas: {ex.Message}");
                return new List<Tarea>();
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<Tarea> ObtenerTareasPorCuenta(Guid cuentaId)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id, AccountId, Nombre, Descripcion, " +
                    "FechaCreacion, FechaLimite, DuracionEstimada, Prioridad," +
                    "Responsable, Estado FROM Tarea WHERE AccountId = @AccountId";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@AccountId", cuentaId);
                SqlDataReader reader = command.ExecuteReader();
                List<Tarea> tareas = new List<Tarea>();
                while (reader.Read())
                {           
                    Tarea tarea = new(
                        reader.GetGuid(1), //Guid idCuenta,
                        reader.GetString(2), //string nombre,
                        reader.GetString(3), //string? descripcion,
                        reader.GetInt32(6), //int? duracionEstimada,
                        (Prioridad)reader.GetInt16(7), //object? prioridadTarea,
                        reader.GetDateTime(5), //DateTime? fechaLimite,
                        reader.IsDBNull(8) ? null : new Usuario()
                        {
                            Id = reader.GetInt32(8) //object? responsable
                        }
                    )
                    {
                        Id = reader.GetInt32(0),
                        FechaCreacion = reader.GetDateTime(4),
                        EstadoTarea = (Estado)reader.GetInt16(9)
                    };
                    tareas.Add(tarea);
                }
                return tareas;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener las tareas por cuenta: {ex.Message}");
                return new List<Tarea>();
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }

        public List<Tarea> ObtenerTareasPorUsuario(Guid cuentaId)
        {
            SqlConnection connection = new SqlConnection(Constantes.CONEXION_BD);
            try
            {
                connection.Open();
                string query = "SELECT Id, AccountId, Nombre, Descripcion, " +
                    "FechaCreacion, FechaLimite, DuracionEstimada, Prioridad," +
                    "Responsable, Estado FROM Tarea WHERE Responsable = @Responsable";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Responsable", cuentaId);
                SqlDataReader reader = command.ExecuteReader();
                List<Tarea> tareas = new List<Tarea>();
                while (reader.Read())
                {
                    Tarea tarea = new(
                        reader.GetGuid(1),
                        reader.GetString(2),
                        reader.GetString(3),
                        reader.GetInt32(6),
                        (Prioridad)reader.GetInt32(7),
                        reader.GetDateTime(5),
                        reader.IsDBNull(8) ? null : (Guid?)reader.GetGuid(8)
                    )
                    {
                        Id = reader.GetInt32(0),
                        FechaCreacion = reader.GetDateTime(4),
                        EstadoTarea = (Estado)reader.GetInt32(9)
                    };
                    tareas.Add(tarea);
                }
                return tareas;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al obtener las tareas por usuario: {ex.Message}");
                return new List<Tarea>();
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                    connection.Close();
            }
        }
    }
}
