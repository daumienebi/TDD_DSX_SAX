using Api.Dtos;
using Api.Servicios;
using Backend;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [Route("api/usuarios")]
    [ApiController]
    public class UsuariosController : ApiControllerBase
    {
        private readonly UsuarioServicio _servicio;

        public UsuariosController(IDatos datos)
        {
            _servicio = new UsuarioServicio(datos);
        }

        [HttpGet]
        public IActionResult Get([FromQuery] string? nombre = null, [FromQuery] bool? activo = null)
            => Ok(_servicio.ObtenerTodos(nombre, activo));

        [HttpGet("{id}")]
        public IActionResult Get(int id)
            => TraducirRespuesta(_servicio.ObtenerPorId(id));

        [HttpPost]
        public IActionResult Post([FromBody] CrearUsuarioDto? dto)
        {
            var resultado = _servicio.Crear(dto);
            if (resultado.Estado == EstadoOperacion.Creado && resultado.Datos != null)
            {
                return CreatedAtAction(nameof(Get), new { id = resultado.Datos.Id }, resultado.Datos);
            }

            return TraducirRespuesta(resultado);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] ActualizarUsuarioDto? dto)
            => TraducirRespuesta(_servicio.Actualizar(id, dto));

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
            => TraducirRespuesta(_servicio.Eliminar(id));

        [HttpPost("validar")]
        public IActionResult Validar([FromBody] ValidarCredencialesDto? dto)
            => TraducirRespuesta(_servicio.ValidarCredenciales(dto));

        [HttpPatch("{id}/password")]
        public IActionResult CambiarPassword(int id, [FromBody] CambiarPasswordDto? dto)
            => TraducirRespuesta(_servicio.CambiarPassword(id, dto));
    }
}
