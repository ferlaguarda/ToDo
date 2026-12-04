using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ToDo.Entities;
using ToDo.Dominio;

namespace ToDo.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TareasController : ControllerBase
    {
        private GestorTarea _gestorTarea = new GestorTarea();

        [HttpGet()]
        public IEnumerable<Tarea> Get()
        {
            return _gestorTarea.ObtenerTareasPorCuenta(new Guid("743DDE6A-DAA5-4372-BD3A-F954AD3B9DC3"));
        }
    }
}
