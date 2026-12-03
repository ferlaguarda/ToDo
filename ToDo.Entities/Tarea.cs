using ToDo.Entities.Enumerados;

namespace ToDo.Entities
{
    public class Tarea
    {
        public int Id { get; set; }
        public Guid IdCuenta { get; set; }
        public string Nombre { get; set; }
        public string? Descripcion { get; set; }
        public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;
        public DateTime? FechaLimite { get; set; }
        public int? DuracionEstimada { get; set; }
        public Estado EstadoTarea { get; set; }
        public Prioridad PrioridadTarea { get; set; }
        public List<Nota>? Notas { get; set; }
        public List<Comentario>? Comentarios { get; set; }
        public Usuario? Responsable { get; set; }

        public Tarea() { }

        public Tarea(Guid idCuenta, string nombre, string? descripcion, int? duracionEstimada,
            object? prioridadTarea, DateTime? fechaLimite, object? responsable)
        {
            IdCuenta = idCuenta;
            Nombre = nombre;
            Descripcion = descripcion;
            DuracionEstimada = duracionEstimada;
            FechaLimite = fechaLimite;
            FechaCreacion = DateTime.UtcNow;
            EstadoTarea = Estado.Pendiente;
            if (prioridadTarea is Prioridad prioridad)
                PrioridadTarea = prioridad;
            else
                PrioridadTarea = Prioridad.Media;
            if (responsable is Usuario usuario)
                Responsable = usuario;
            EstadoTarea = Estado.Pendiente;
        }

        public override bool Equals(object? obj)
        {
            if (obj is null)
                return false;
            return this.Id == (obj as Tarea).Id;
         }

        public void IsValid()
        {
            if(string.IsNullOrWhiteSpace(Nombre))
                throw new ArgumentException("El nombre de la tarea no puede estar vacío.");
            
            if (DuracionEstimada.HasValue && DuracionEstimada.Value < 0)
                throw new ArgumentException("La duración estimada no puede ser negativa.");
            
            if (FechaLimite.HasValue && FechaLimite.Value < FechaCreacion)
                throw new ArgumentException("La fecha límite no puede ser anterior a la fecha de creación.");

        }

        public void SetResponsable(Usuario owner)
        {
            Responsable = owner;
        }
    }
}
