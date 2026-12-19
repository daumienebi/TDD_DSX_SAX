using Api.Controllers;
using Api.Dtos;
using Backend;
using Microsoft.AspNetCore.Mvc;
using Nucleo.Modelos;

namespace ApiTest.Controllers;

[TestClass]
public class UsuariosControllerUnitTest
{
    private IDatos _datos = null!;
    private UsuariosController _controller = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _datos = new Datos();
        _controller = new UsuariosController(_datos);
    }

    // =========================================================
    // GET /api/usuarios
    // =========================================================

    [TestMethod]
    public void Get_SinFiltros_DevuelveOkConTodosLosUsuarios()
    {
        IActionResult respuesta = _controller.Get();

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<UsuarioRespuestaDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.HasCount(3, lista);
    }

    [TestMethod]
    public void Get_FiltroNombre_DevuelveCoincidentes()
    {
        IActionResult respuesta = _controller.Get(nombre: "Juan");

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<UsuarioRespuestaDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.HasCount(1, lista);
        Assert.AreEqual("Juan", lista[0].Nombre);
    }

    [TestMethod]
    public void Get_FiltroActivo_DevuelveSoloConEseEstado()
    {
        _datos.LeerUsuario(2)!.Activo = false;

        IActionResult respuesta = _controller.Get(activo: false);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var lista = (((OkObjectResult)respuesta).Value as IEnumerable<UsuarioRespuestaDto>)?.ToList();
        Assert.IsNotNull(lista);
        Assert.HasCount(1, lista);
        Assert.AreEqual(2, lista[0].Id);
    }

    // =========================================================
    // GET /api/usuarios/{id}
    // =========================================================

    [TestMethod]
    public void GetPorId_Existente_DevuelveOkConUsuario()
    {
        IActionResult respuesta = _controller.Get(1);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var usuario = ((OkObjectResult)respuesta).Value as UsuarioRespuestaDto;
        Assert.IsNotNull(usuario);
        Assert.AreEqual(1, usuario.Id);
        Assert.AreEqual("admin@admin.com", usuario.Email);
    }

    [TestMethod]
    public void GetPorId_Inexistente_DevuelveNotFound()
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
    // POST /api/usuarios
    // =========================================================

    [TestMethod]
    public void Post_UsuarioValido_DevuelveCreated()
    {
        var dto = new CrearUsuarioDto
        {
            Nombre = "Derick",
            Apellidos = "Sax",
            Email = "derick@sax.com",
            Password = "P@ssw0rd1"
        };

        IActionResult respuesta = _controller.Post(dto);

        Assert.IsInstanceOfType(respuesta, typeof(CreatedAtActionResult));
        var creado = ((CreatedAtActionResult)respuesta).Value as UsuarioRespuestaDto;
        Assert.IsNotNull(creado);
        Assert.AreEqual(4, creado.Id);
        Assert.AreEqual("derick@sax.com", creado.Email);
    }

    [TestMethod]
    public void Post_UsuarioNulo_DevuelveBadRequest()
    {
        IActionResult respuesta = _controller.Post(null);

        Assert.IsInstanceOfType(respuesta, typeof(BadRequestObjectResult));
    }

    [TestMethod]
    public void Post_EmailDuplicado_DevuelveConflict()
    {
        var dto = new CrearUsuarioDto
        {
            Nombre = "Otro",
            Apellidos = "Admin",
            Email = "admin@admin.com",
            Password = "P@ssw0rd1"
        };

        IActionResult respuesta = _controller.Post(dto);

        Assert.IsInstanceOfType(respuesta, typeof(ConflictObjectResult));
    }

    [TestMethod]
    [DataRow("", "Apellidos", "nuevo@test.com", "P@ssw0rd1")]       // Nombre vacío
    [DataRow("Nombre", "Apellidos", "sin-arroba", "P@ssw0rd1")]     // Email inválido
    [DataRow("Nombre", "Apellidos", "nuevo@test.com", "1234")]      // Password débil
    public void Post_DatosInvalidos_DevuelveBadRequest(string nombre, string apellidos, string email, string password)
    {
        var dto = new CrearUsuarioDto
        {
            Nombre = nombre,
            Apellidos = apellidos,
            Email = email,
            Password = password
        };

        IActionResult respuesta = _controller.Post(dto);

        Assert.IsInstanceOfType(respuesta, typeof(BadRequestObjectResult));
    }

    // =========================================================
    // PUT /api/usuarios/{id}
    // =========================================================

    [TestMethod]
    public void Put_ExistenteValido_ModificaSinCambiarPassword()
    {
        var dto = new ActualizarUsuarioDto
        {
            Nombre = "Juan Editado",
            Apellidos = "Pérez",
            Email = "a@a.com",
            Activo = false
        };

        IActionResult respuesta = _controller.Put(2, dto);

        Assert.IsInstanceOfType(respuesta, typeof(OkObjectResult));
        var actualizado = ((OkObjectResult)respuesta).Value as UsuarioRespuestaDto;
        Assert.IsNotNull(actualizado);
        Assert.AreEqual("Juan Editado", actualizado.Nombre);
        Assert.IsFalse(actualizado.Activo);
        Assert.IsTrue(_datos.LeerUsuario(2)!.CompruebaPassword("password1"));
    }

    [TestMethod]
    public void Put_Inexistente_DevuelveNotFound()
    {
        var dto = new ActualizarUsuarioDto { Nombre = "X", Apellidos = "Y", Email = "x@y.com" };

        IActionResult respuesta = _controller.Put(999, dto);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    [TestMethod]
    public void Put_EmailDeOtroUsuario_DevuelveConflict()
    {
        var dto = new ActualizarUsuarioDto { Nombre = "Juan", Apellidos = "Pérez", Email = "admin@admin.com" };

        IActionResult respuesta = _controller.Put(2, dto);

        Assert.IsInstanceOfType(respuesta, typeof(ConflictObjectResult));
    }

    // =========================================================
    // DELETE /api/usuarios/{id}
    // =========================================================

    [TestMethod]
    public void Delete_Existente_DevuelveNoContentYElimina()
    {
        IActionResult respuesta = _controller.Delete(3);

        Assert.IsInstanceOfType(respuesta, typeof(NoContentResult));
        Assert.IsNull(_datos.LeerUsuario(3));
    }

    [TestMethod]
    public void Delete_Inexistente_DevuelveNotFound()
    {
        IActionResult respuesta = _controller.Delete(999);

        Assert.IsInstanceOfType(respuesta, typeof(NotFoundResult));
    }

    // =========================================================
    // POST /api/usuarios/validar - DDT CON LISTA DE TUPLAS
    // =========================================================

    private static readonly List<(string Email, string Password, int CodigoEsperado)> CasosTuplasValidacion =
    [
        ("admin@admin.com", "admin123", 200),
        ("admin@admin.com", "incorrecta", 401),
        ("noexiste@ubu.es", "admin123", 401),
        ("", "admin123", 400)
    ];

    public static IEnumerable<object[]> DatosValidarCredenciales()
        => CasosTuplasValidacion.Select(c => new object[] { c.Email, c.Password, c.CodigoEsperado });

    [TestMethod]
    [DynamicData(nameof(DatosValidarCredenciales))]
    public void Validar_DDT_Tuplas_DevuelveCodigoEsperado(string email, string password, int codigoEsperado)
    {
        var dto = new ValidarCredencialesDto { Email = email, Password = password };

        IActionResult respuesta = _controller.Validar(dto);

        Assert.AreEqual(codigoEsperado, ObtenerCodigoHttp(respuesta));
    }

    [TestMethod]
    public void Validar_UsuarioInactivo_DevuelveUnauthorized()
    {
        _datos.LeerUsuario(2)!.Activo = false;
        var dto = new ValidarCredencialesDto { Email = "a@a.com", Password = "password1" };

        IActionResult respuesta = _controller.Validar(dto);

        Assert.IsInstanceOfType(respuesta, typeof(UnauthorizedObjectResult));
    }

    // =========================================================
    // PATCH /api/usuarios/{id}/password - DDT DESDE FICHERO CSV
    // =========================================================

    public static IEnumerable<object[]> DatosCambiarPasswordDesdeCsv()
    {
        string rutaCsv = Path.Combine(AppContext.BaseDirectory, "DatosPrueba", "cambios_password.csv");
        foreach (string linea in File.ReadAllLines(rutaCsv).Skip(1))
        {
            if (string.IsNullOrWhiteSpace(linea)) continue;
            string[] cols = linea.Split(',');
            yield return new object[]
            {
                int.Parse(cols[0]),
                cols[1],
                cols[2],
                int.Parse(cols[3]),
                cols[4]
            };
        }
    }

    [TestMethod]
    [DynamicData(nameof(DatosCambiarPasswordDesdeCsv))]
    public void CambiarPassword_DDT_Csv_DevuelveCodigoEsperado(
        int idUsuario, string passwordActual, string passwordNueva, int codigoEsperado, string descripcion)
    {
        var dto = new CambiarPasswordDto { PasswordActual = passwordActual, PasswordNueva = passwordNueva };

        IActionResult respuesta = _controller.CambiarPassword(idUsuario, dto);

        Assert.AreEqual(codigoEsperado, ObtenerCodigoHttp(respuesta), descripcion);
        if (codigoEsperado == 204)
        {
            Assert.IsTrue(_datos.LeerUsuario(idUsuario)!.CompruebaPassword(passwordNueva));
        }
    }

    private static int ObtenerCodigoHttp(IActionResult respuesta)
    {
        if (respuesta is OkObjectResult) return 200;
        if (respuesta is CreatedAtActionResult) return 201;
        if (respuesta is NoContentResult) return 204;
        if (respuesta is BadRequestObjectResult || respuesta is BadRequestResult) return 400;
        if (respuesta is UnauthorizedObjectResult || respuesta is UnauthorizedResult) return 401;
        if (respuesta is NotFoundResult || respuesta is NotFoundObjectResult) return 404;
        if (respuesta is ConflictObjectResult || respuesta is ConflictResult) return 409;
        return -1;
    }
}
