using Api.Dtos;
using Api.Servicios;
using Backend;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/proyectos")]
    [ApiController]
    public class ProyectosController : ApiControllerBase
    {
        private readonly ProyectoServicio _servicio;

        public ProyectosController(IDatos datos)
        {
            _servicio = new ProyectoServicio(datos);
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_servicio.ObtenerTodos());
        }

        [HttpGet("{idProyecto}")]
        public IActionResult Get(int idProyecto)
        {
            return TraducirRespuesta(_servicio.ObtenerPorId(idProyecto));
        }

        [HttpGet("{idProyecto}/usuarios")]
        public IActionResult GetUsuarios(int idProyecto)
        {
            return TraducirRespuesta(_servicio.ObtenerUsuarios(idProyecto));
        }

        [HttpGet("{idProyecto}/usuarios/{idUsuario}/rol")]
        public IActionResult GetRolUsuario(int idProyecto, int idUsuario)
        {
            return TraducirRespuesta(_servicio.ObtenerRolUsuario(idProyecto, idUsuario));
        }

        [HttpPost("{idProyecto}/usuarios")]
        public IActionResult AsignarUsuario(int idProyecto, [FromBody] AsignarUsuarioProyectoDto? dto)
        {
            var resultado = _servicio.AsignarUsuario(idProyecto, dto);
            if (resultado.Estado == EstadoOperacion.Creado && resultado.Datos != null)
            {
                return CreatedAtAction(nameof(GetRolUsuario), new { idProyecto, idUsuario = resultado.Datos.IdUsuario }, resultado.Datos);
            }

            return TraducirRespuesta(resultado);
        }

        [HttpPut("{idProyecto}/usuarios/{idUsuario}/rol")]
        public IActionResult ModificarRolUsuario(int idProyecto, int idUsuario, [FromBody] ModificarRolProyectoDto? dto)
        {
            return TraducirRespuesta(_servicio.ModificarRolUsuario(idProyecto, idUsuario, dto));
        }

        [HttpDelete("{idProyecto}/usuarios/{idUsuario}")]
        public IActionResult EliminarUsuario(int idProyecto, int idUsuario)
        {
            return TraducirRespuesta(_servicio.EliminarUsuario(idProyecto, idUsuario));
        }

        [HttpGet("{idProyecto}/usuarios/{idUsuario}/acceso")]
        public IActionResult ComprobarAcceso(int idProyecto, int idUsuario)
        {
            return TraducirRespuesta(_servicio.ComprobarAcceso(idProyecto, idUsuario));
        }
    }
}
