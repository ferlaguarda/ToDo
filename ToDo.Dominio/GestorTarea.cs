#region Using
using ToDo.Entities;
using ToDo.Persistencia.Interfaces; 
#endregion

namespace ToDo.Dominio
{
    public class GestorTarea
    {
        ITareaPersistencia? _persistenciaTarea;

        public GestorTarea()
        {
            _persistenciaTarea = new Persistencia.DalDataBase.TareaDb();
        }

        public int CrearTarea(Tarea tarea)
        {
            if (_persistenciaTarea == null) 
                throw new InvalidOperationException("Persistencia no inicializada");

            var account = new Persistencia.DalDataBase.CuentaDb()
                .BuscarCuentaPorId(tarea.IdCuenta);
            if (account == null)
                throw new Exception("Cuenta no encontrada");

            if(tarea.Responsable is null)
                tarea.SetResponsable(account.Owner);

            return _persistenciaTarea.CrearTarea(tarea);
        }

        public List<Tarea> ObtenerTareasPorCuenta(Guid cuentaId)
        {
            if (_persistenciaTarea == null)
                throw new InvalidOperationException("Persistencia no inicializada");

            var todasLasTareas = _persistenciaTarea.ObtenerTareasPorCuenta(cuentaId);
            return todasLasTareas;
        }

        public List<Tarea> ObtenerTareasPorUsuario(Guid cuentaId)
        {
            throw new NotImplementedException();

        }

        public bool ActualizarTarea(Tarea tarea)
        {
            throw new NotImplementedException();
        }

        public bool EliminarTarea(int tareaId)
        {
            if (_persistenciaTarea == null)
                throw new InvalidOperationException("Persistencia no inicializada");

            var tarea = _persistenciaTarea.BuscarTareaPorId(tareaId);
            if (tarea == null)
                throw new Exception("Tarea no encontrada");

            return _persistenciaTarea.EliminarTarea(tarea);
        }
    }
}
