using Api.Controllers;
using Api.Dtos;
using Backend;
using Microsoft.AspNetCore.Mvc;

namespace ApiTest.Controllers;

[TestClass]
public class ProyectosControllerUnitTest
{
    private IDatos _datos = null!;
    private ProyectosController _controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _datos = new Datos();
        _controller = new ProyectosController(_datos);
    }

    // =========================================================
    // GET /api/proyectos
    // =========================================================

    [TestMethod]
    public void Get_DevuelveOkConTodosLosProyectos()
    {
        IActionResult respuesta = _controller.Get();

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<ProyectoRespuestaDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.HasCount(3, lista);
    }

    // =========================================================
    // GET /api/proyectos/{idProyecto}
    // =========================================================

    [TestMethod]
    public void GetPorId_ProyectoExistente_DevuelveOkConProyecto()
    {
        IActionResult respuesta = _controller.Get(1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var proyecto = ((OkObjectResult)respuesta).Value as ProyectoRespuestaDto;
        Assert.IsNotNull(proyecto);
        Assert.AreEqual(1, proyecto.Id);
        Assert.AreEqual("SAX DSX", proyecto.Nombre);
    }

    [TestMethod]
    public void GetPorId_ProyectoInexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.Get(999);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void GetPorId_IdNoValido_DevuelveBadRequest()
    {
        IActionResult respuesta = _controller.Get(0);

        Assert.IsInstanceOfType(respuesta, typeof(BadRequestObjectResult));
    }

    // =========================================================
    // GET /api/proyectos/{idProyecto}/usuarios
    // =========================================================

    [TestMethod]
    public void GetUsuarios_ProyectoConUsuarios_DevuelveOkConLista()
    {
        IActionResult respuesta = _controller.GetUsuarios(1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<UsuarioProyectoDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.HasCount(2, lista);
    }

    [TestMethod]
    public void GetUsuarios_ProyectoSinUsuarios_DevuelveOkConListaVacia()
    {
        IActionResult respuesta = _controller.GetUsuarios(3);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<UsuarioProyectoDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.IsEmpty(lista);
    }

    [TestMethod]
    public void GetUsuarios_ProyectoInexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.GetUsuarios(999);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // GET /api/proyectos/{idProyecto}/usuarios/{idUsuario}/rol
    // =========================================================

    [TestMethod]
    public void GetRolUsuario_UsuarioAsignado_DevuelveOkConRol()
    {
        IActionResult respuesta = _controller.GetRolUsuario(1, 1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var rol = ((OkObjectResult)respuesta).Value as RolRespuestaDto;
        Assert.IsNotNull(rol);
        Assert.AreEqual(1, rol.Id);
        Assert.AreEqual("Administrador", rol.Nombre);
    }

    [TestMethod]
    public void GetRolUsuario_ProyectoInexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.GetRolUsuario(999, 1);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void GetRolUsuario_UsuarioNoAsignado_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.GetRolUsuario(1, 3);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // POST /api/proyectos/{idProyecto}/usuarios - ASIGNAR
    // =========================================================

    [TestMethod]
    public void AsignarUsuario_Valido_DevuelveCreated()
    {
        var dto = new AsignarUsuarioProyectoDto { IdUsuario = 3, IdRol = 2 };

        IActionResult respuesta = _controller.AsignarUsuario(1, dto);

        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));
        var asignado = ((CreatedAtActionResult)respuesta).Value as UsuarioProyectoDto;
        Assert.IsNotNull(asignado);
        Assert.AreEqual(3, asignado.IdUsuario);
        Assert.AreEqual(2, asignado.IdRol);
    }

    [TestMethod]
    public void AsignarUsuario_ProyectoNoExiste_DevuelveNotFound()
    {
        var dto = new AsignarUsuarioProyectoDto { IdUsuario = 3, IdRol = 2 };

        IActionResult respuesta = _controller.AsignarUsuario(999, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void AsignarUsuario_UsuarioNoExiste_DevuelveNotFound()
    {
        var dto = new AsignarUsuarioProyectoDto { IdUsuario = 999, IdRol = 2 };

        IActionResult respuesta = _controller.AsignarUsuario(1, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void AsignarUsuario_RolNoExiste_DevuelveNotFound()
    {
        var dto = new AsignarUsuarioProyectoDto { IdUsuario = 3, IdRol = 999 };

        IActionResult respuesta = _controller.AsignarUsuario(1, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void AsignarUsuario_UsuarioYaAsignado_DevuelveConflict()
    {
        var dto = new AsignarUsuarioProyectoDto { IdUsuario = 2, IdRol = 1 };

        IActionResult respuesta = _controller.AsignarUsuario(1, dto);

        Assert.IsInstanceOfType(respuesta, typeof(ConflictObjectResult));
    }

    // =========================================================
    // PUT /api/proyectos/{idProyecto}/usuarios/{idUsuario}/rol
    // =========================================================

    [TestMethod]
    public void ModificarRol_Valido_DevuelveOkYActualizaRol()
    {
        var dto = new ModificarRolProyectoDto { IdRol = 1 };

        IActionResult respuesta = _controller.ModificarRolUsuario(1, 2, dto);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var rol = ((OkObjectResult)respuesta).Value as RolRespuestaDto;
        Assert.IsNotNull(rol);
        Assert.AreEqual(1, rol.Id);
        Assert.AreEqual(1, _datos.AsignacionesProyecto[1][2]);
    }

    [TestMethod]
    public void ModificarRol_ProyectoInexistente_DevuelveNotFound()
    {
        var dto = new ModificarRolProyectoDto { IdRol = 1 };

        IActionResult respuesta = _controller.ModificarRolUsuario(999, 2, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void ModificarRol_UsuarioNoAsignado_DevuelveNotFound()
    {
        var dto = new ModificarRolProyectoDto { IdRol = 1 };

        IActionResult respuesta = _controller.ModificarRolUsuario(1, 3, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void ModificarRol_RolInexistente_DevuelveNotFound()
    {
        var dto = new ModificarRolProyectoDto { IdRol = 999 };

        IActionResult respuesta = _controller.ModificarRolUsuario(1, 2, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // DELETE /api/proyectos/{idProyecto}/usuarios/{idUsuario}
    // =========================================================

    [TestMethod]
    public void EliminarUsuarioProyecto_Asignado_EliminaAsignacionYConservaUsuario()
    {
        IActionResult respuesta = _controller.EliminarUsuario(1, 2);

        Assert.IsInstanceOfType(respuesta, typeof(NoContentResult));
        Assert.IsFalse(_datos.AsignacionesProyecto[1].ContainsKey(2));
        Assert.IsNotNull(_datos.LeerUsuario(2));
    }

    [TestMethod]
    public void EliminarUsuarioProyecto_ProyectoInexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.EliminarUsuario(999, 2);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void EliminarUsuarioProyecto_UsuarioNoAsignado_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.EliminarUsuario(1, 3);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // GET /api/proyectos/{idProyecto}/usuarios/{idUsuario}/acceso
    // =========================================================

    [TestMethod]
    public void ComprobarAcceso_ProyectoActivoYUsuarioAsignado_DevuelveTrue()
    {
        IActionResult respuesta = _controller.ComprobarAcceso(2, 1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var acceso = ((OkObjectResult)respuesta).Value as AccesoProyectoDto;
        Assert.IsNotNull(acceso);
        Assert.IsTrue(acceso.TieneAcceso);
    }

    [TestMethod]
    public void ComprobarAcceso_ProyectoActivoPublicoSinAsignacion_DevuelveTrue()
    {
        IActionResult respuesta = _controller.ComprobarAcceso(3, 2);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var acceso = ((OkObjectResult)respuesta).Value as AccesoProyectoDto;
        Assert.IsNotNull(acceso);
        Assert.IsTrue(acceso.TieneAcceso);
    }

    [TestMethod]
    public void ComprobarAcceso_ProyectoPrivadoSinAsignacion_DevuelveFalse()
    {
        _datos.LeerProyecto(3)!.EsPublico = false;

        IActionResult respuesta = _controller.ComprobarAcceso(3, 2);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var acceso = ((OkObjectResult)respuesta).Value as AccesoProyectoDto;
        Assert.IsNotNull(acceso);
        Assert.IsFalse(acceso.TieneAcceso);
    }

    [TestMethod]
    public void ComprobarAcceso_ProyectoInactivo_DevuelveFalse()
    {
        // Proyecto 1 (SAX DSX) tiene EsActivo = false en Datos
        IActionResult respuesta = _controller.ComprobarAcceso(1, 1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var acceso = ((OkObjectResult)respuesta).Value as AccesoProyectoDto;
        Assert.IsNotNull(acceso);
        Assert.IsFalse(acceso.TieneAcceso);
    }

    [TestMethod]
    public void ComprobarAcceso_ProyectoOUsuarioInexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.ComprobarAcceso(999, 1);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }
}
