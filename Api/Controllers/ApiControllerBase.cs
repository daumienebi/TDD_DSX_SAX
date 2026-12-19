using Api.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    public abstract class ApiControllerBase : ControllerBase
    {
        protected IActionResult TraducirRespuesta<T>(ResultadoOperacion<T> resultado)
        {
            switch (resultado.Estado)
            {
                case EstadoOperacion.Ok:
                    return Ok(resultado.Datos);
                case EstadoOperacion.SinContenido:
                    return NoContent();
                case EstadoOperacion.DatosInvalidos:
                    return BadRequest(resultado.Mensaje);
                case EstadoOperacion.NoEncontrado:
                    return NotFound();
                case EstadoOperacion.Conflicto:
                    return Conflict(resultado.Mensaje);
                case EstadoOperacion.NoAutorizado:
                    return Unauthorized(resultado.Mensaje);
                default:
                    return StatusCode(500);
            }
        }
    }
}
