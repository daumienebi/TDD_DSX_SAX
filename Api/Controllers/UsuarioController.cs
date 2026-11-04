using Backend;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuarioController
    {
        Datos datos;
        public UsuarioController()
        {
            datos = new Datos();
        }

        [HttpPost]
        public IActionResult Post(Usuario usuario)
        {
            try
            {
                Usuario retorno = datos.GuardarUsuario(usuario);
            }catch(ArgumentException ex)
            {
                return new BadRequestResult();
            }
            return new CreatedAtActionResult("Get", "Usuario", new { id = usuario.Id }, usuario);
            // try with CreatedAtAction

        }
    }
}