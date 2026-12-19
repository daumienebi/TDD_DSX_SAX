using Api.Dtos;
using Backend;
using Nucleo.Modelos;
using Nucleo.Seguridad;

namespace Api.Servicios
{
    public class UsuarioServicio
    {
        private readonly IDatos _datos;

        public UsuarioServicio(IDatos datos)
        {
            _datos = datos;
        }

        public List<UsuarioRespuestaDto> ObtenerTodos(string? nombre, bool? activo)
        {
            IEnumerable<Usuario> usuarios = _datos.Usuarios.Values;

            if (!string.IsNullOrWhiteSpace(nombre))
                usuarios = usuarios.Where(u => u.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase));

            if (activo.HasValue)
                usuarios = usuarios.Where(u => u.Activo == activo.Value);

            return usuarios.Select(Mapear).ToList();
        }

        public ResultadoOperacion<UsuarioRespuestaDto> ObtenerPorId(int id)
        {
            if (id <= 0)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "El identificador debe ser mayor que cero.");

            Usuario? usuario = _datos.LeerUsuario(id);
            if (usuario == null)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            return ResultadoOperacion<UsuarioRespuestaDto>.Exito(Mapear(usuario));
        }

        public ResultadoOperacion<UsuarioRespuestaDto> Crear(CrearUsuarioDto? dto)
        {
            if (dto == null || AlgunTextoVacio(dto.Nombre, dto.Apellidos, dto.Email, dto.Password))
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "Todos los campos obligatorios deben estar informados.");

            if (!EsEmailValido(dto.Email))
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "El formato del email no es válido.");

            if (!ServicioContrasenas.EsValida(dto.Password))
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "La contraseña no cumple los requisitos de seguridad.");

            if (_datos.LeerUsuario(dto.Email) != null)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.Conflicto, "Ya existe un usuario con ese email.");

            Rol? rol = _datos.LeerRol(dto.IdRol) ?? _datos.LeerRol(2);
            if (rol == null)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "El rol indicado no existe.");

            var nuevo = new Usuario(dto.Nombre, dto.Apellidos, dto.Email, rol, dto.Activo, DateTime.Now.AddDays(365), dto.Password);
            Usuario guardado = _datos.GuardarUsuario(nuevo)!;

            return ResultadoOperacion<UsuarioRespuestaDto>.Exito(Mapear(guardado), EstadoOperacion.Creado);
        }

        public ResultadoOperacion<UsuarioRespuestaDto> Actualizar(int id, ActualizarUsuarioDto? dto)
        {
            if (id <= 0 || dto == null || AlgunTextoVacio(dto.Nombre, dto.Apellidos) || !EsEmailValido(dto.Email))
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "Datos de actualización no válidos.");

            Usuario? existente = _datos.LeerUsuario(id);
            if (existente == null)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            Usuario? otroConEmail = _datos.LeerUsuario(dto.Email);
            if (otroConEmail != null && otroConEmail.Id != id)
                return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.Conflicto, "Ya existe otro usuario con ese email.");

            if (dto.IdRol.HasValue)
            {
                Rol? rol = _datos.LeerRol(dto.IdRol.Value);
                if (rol == null)
                    return ResultadoOperacion<UsuarioRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "El rol indicado no existe.");
                existente.Rol = rol;
            }

            existente.Nombre = dto.Nombre;
            existente.Apellidos = dto.Apellidos;
            existente.Email = dto.Email;
            existente.Activo = dto.Activo;
            _datos.GuardarUsuario(existente);

            return ResultadoOperacion<UsuarioRespuestaDto>.Exito(Mapear(existente));
        }

        public ResultadoOperacion<bool> Eliminar(int id)
        {
            if (id <= 0)
                return ResultadoOperacion<bool>.Error(EstadoOperacion.DatosInvalidos, "El identificador debe ser mayor que cero.");

            if (_datos.EliminarUsuario(id) == null)
                return ResultadoOperacion<bool>.Error(EstadoOperacion.NoEncontrado);

            return ResultadoOperacion<bool>.SinContenido();
        }

        public ResultadoOperacion<ValidacionRespuestaDto> ValidarCredenciales(ValidarCredencialesDto? dto)
        {
            if (dto == null || AlgunTextoVacio(dto.Email, dto.Password))
                return ResultadoOperacion<ValidacionRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "Debe indicar email y contraseña.");

            Usuario? usuario = _datos.LeerUsuario(dto.Email);
            if (usuario == null || !usuario.Activo || !usuario.CompruebaPassword(dto.Password))
                return ResultadoOperacion<ValidacionRespuestaDto>.Error(EstadoOperacion.NoAutorizado, "Credenciales inválidas o usuario inactivo.");

            return ResultadoOperacion<ValidacionRespuestaDto>.Exito(new ValidacionRespuestaDto
            {
                Valido = true,
                IdUsuario = usuario.Id,
                Email = usuario.Email
            });
        }

        public ResultadoOperacion<bool> CambiarPassword(int id, CambiarPasswordDto? dto)
        {
            if (id <= 0 || dto == null || AlgunTextoVacio(dto.PasswordActual, dto.PasswordNueva))
                return ResultadoOperacion<bool>.Error(EstadoOperacion.DatosInvalidos, "Debe indicar la contraseña actual y la nueva.");

            Usuario? usuario = _datos.LeerUsuario(id);
            if (usuario == null)
                return ResultadoOperacion<bool>.Error(EstadoOperacion.NoEncontrado);

            try
            {
                usuario.CambiaPassword(dto.PasswordActual, dto.PasswordNueva);
                _datos.GuardarUsuario(usuario);
                return ResultadoOperacion<bool>.SinContenido();
            }
            catch (Exception ex)
            {
                return ResultadoOperacion<bool>.Error(EstadoOperacion.DatosInvalidos, ex.Message);
            }
        }

        private static bool AlgunTextoVacio(params string?[] textos)
            => textos.Any(string.IsNullOrWhiteSpace);

        private static bool EsEmailValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            int arroba = email.IndexOf('@');
            return arroba > 0 && arroba < email.Length - 1;
        }

        private static UsuarioRespuestaDto Mapear(Usuario u) => new()
        {
            Id = u.Id,
            Nombre = u.Nombre,
            Apellidos = u.Apellidos,
            Email = u.Email,
            Activo = u.Activo,
            IdRol = u.Rol?.Id ?? 0,
            NombreRol = u.Rol?.Nombre ?? string.Empty,
            FechaCaducidad = u.FechaCaducidad,
            TieneCredencialesConfiguradas = u.TieneCredencialesConfiguradas
        };
    }
}
