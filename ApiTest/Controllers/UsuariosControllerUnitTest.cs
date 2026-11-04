using Api.Controllers;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace ApiTest;

[TestClass]
public class UsuariosControllerUnitTest
{

    private UsuarioController controller;
    [TestInitialize]
    public void Inicializar()
    {
        controller = new UsuarioController();
    }

    [TestMethod]
    /// <summary>
    /// Crea un usuario válido y verifica que la respuesta sea correcta.
    /// </summary>
    public void Post_UsuarioValido_DevuelveResultadoCorrecto()
    {
        // Arrange
        Rol rol = new Rol("Admin", "Papi");
        var usuario = new Usuario("Derick", "Sax", "derick@sax.com", rol, true, DateTime.Now, "password123");

        // Action
        IActionResult respuesta = controller.Post(usuario);

        // Assert
        
        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));

        CreatedAtActionResult resultado = (CreatedAtActionResult)respuesta;

        Usuario usuarioCreado = (Usuario)resultado.Value;

        Assert.AreEqual(usuario.Nombre, usuarioCreado.Nombre);
        Assert.AreEqual(usuario.Apellidos, usuarioCreado.Apellidos);
        Assert.AreEqual(usuario.Email, usuarioCreado.Email);
    }

    [TestMethod]
    /// <summary>
    /// Crea un usuario con el mismo email y verifica que la respuesta sea correcta.
    /// </summary>
    public void Post_UsuarioNoValido_DevuelveConflicto()
    {
        // Arrange
        // public Usuario(string nombre, string apellidos, string email, Rol rol, bool activo, DateTime fechaCaducidad,string password)
        // crear un usuario usando el constructor que recibe nombre, apellidos, email, rol, activo, fechaCaducidad y password

        Rol rol = new Rol("Admin", "Papi");
        Rol rol2 = new Rol("Usuario", "Papito");
        var usuario = new Usuario("Derick1", "Sax1", "derick1@sax.com", rol, true, DateTime.Now, "password123");

        // Action
        IActionResult respuesta = controller.Post(usuario);
        usuario = new Usuario("Derick2", "Sax2", "derick1@sax.com", rol2, true, DateTime.Now, "password1232");

        // Volvemos hacer el post del mismo usuario para que falle
        respuesta = controller.Post(usuario);

        // Assert
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }

    [TestMethod]
    /// <summary>
    /// Crea un usuario con el mismo email y verifica que la respuesta sea correcta.
    /// </summary>
    public void Post_UsuarioNulo_DevuelveConflicto()
    {
        // Arrange
        Usuario usuario = null;
        // Action
        IActionResult respuesta = controller.Post(usuario);

        // Assert
        Assert.IsInstanceOfType(respuesta, typeof(BadRequestResult));
    }
}