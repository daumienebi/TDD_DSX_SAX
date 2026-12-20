using Api.Dtos;
using Backend;
using Nucleo.Modelos;

namespace Api.Servicios
{
    public class ProyectoServicio
    {
        private readonly IDatos _datos;

        public ProyectoServicio(IDatos datos)
        {
            _datos = datos;
        }

        public List<ProyectoRespuestaDto> ObtenerTodos()
        {
            var lista = new List<ProyectoRespuestaDto>();
            foreach (Proyecto p in _datos.Proyectos.Values)
            {
                lista.Add(MapearProyecto(p));
            }
            return lista;
        }

        public ResultadoOperacion<ProyectoRespuestaDto> ObtenerPorId(int idProyecto)
        {
            if (idProyecto <= 0)
                return ResultadoOperacion<ProyectoRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "El identificador del proyecto debe ser mayor que cero.");

            Proyecto? proyecto = _datos.LeerProyecto(idProyecto);
            if (proyecto == null)
                return ResultadoOperacion<ProyectoRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            return ResultadoOperacion<ProyectoRespuestaDto>.Exito(MapearProyecto(proyecto));
        }

        public ResultadoOperacion<List<UsuarioProyectoDto>> ObtenerUsuarios(int idProyecto)
        {
            if (idProyecto <= 0)
                return ResultadoOperacion<List<UsuarioProyectoDto>>.Error(EstadoOperacion.DatosInvalidos, "El identificador del proyecto debe ser mayor que cero.");

            if (_datos.LeerProyecto(idProyecto) == null)
                return ResultadoOperacion<List<UsuarioProyectoDto>>.Error(EstadoOperacion.NoEncontrado);

            var lista = new List<UsuarioProyectoDto>();
            if (_datos.AsignacionesProyecto.ContainsKey(idProyecto))
            {
                foreach (var par in _datos.AsignacionesProyecto[idProyecto])
                {
                    Usuario? usuario = _datos.LeerUsuario(par.Key);
                    Rol? rol = _datos.LeerRol(par.Value);
                    if (usuario != null && rol != null)
                    {
                        lista.Add(MapearUsuarioProyecto(usuario, rol));
                    }
                }
            }

            return ResultadoOperacion<List<UsuarioProyectoDto>>.Exito(lista);
        }

        public ResultadoOperacion<RolRespuestaDto> ObtenerRolUsuario(int idProyecto, int idUsuario)
        {
            if (idProyecto <= 0 || idUsuario <= 0)
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "Los identificadores deben ser mayores que cero.");

            if (_datos.LeerProyecto(idProyecto) == null || _datos.LeerUsuario(idUsuario) == null || !EstaAsignado(idProyecto, idUsuario))
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            Rol? rol = _datos.LeerRol(_datos.AsignacionesProyecto[idProyecto][idUsuario]);
            if (rol == null)
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            return ResultadoOperacion<RolRespuestaDto>.Exito(MapearRol(rol));
        }

        public ResultadoOperacion<UsuarioProyectoDto> AsignarUsuario(int idProyecto, AsignarUsuarioProyectoDto? dto)
        {
            if (idProyecto <= 0 || dto == null || dto.IdUsuario <= 0 || dto.IdRol <= 0)
                return ResultadoOperacion<UsuarioProyectoDto>.Error(EstadoOperacion.DatosInvalidos, "Datos de asignación no válidos.");

            Proyecto? proyecto = _datos.LeerProyecto(idProyecto);
            Usuario? usuario = _datos.LeerUsuario(dto.IdUsuario);
            Rol? rol = _datos.LeerRol(dto.IdRol);
            if (proyecto == null || usuario == null || rol == null)
                return ResultadoOperacion<UsuarioProyectoDto>.Error(EstadoOperacion.NoEncontrado);

            if (EstaAsignado(idProyecto, dto.IdUsuario))
                return ResultadoOperacion<UsuarioProyectoDto>.Error(EstadoOperacion.Conflicto, "El usuario ya tiene un rol asignado en este proyecto.");

            if (!_datos.AsignacionesProyecto.ContainsKey(idProyecto))
                _datos.AsignacionesProyecto[idProyecto] = new Dictionary<int, int>();

            _datos.AsignacionesProyecto[idProyecto][dto.IdUsuario] = dto.IdRol;
            return ResultadoOperacion<UsuarioProyectoDto>.Exito(MapearUsuarioProyecto(usuario, rol), EstadoOperacion.Creado);
        }

        public ResultadoOperacion<RolRespuestaDto> ModificarRolUsuario(int idProyecto, int idUsuario, ModificarRolProyectoDto? dto)
        {
            if (idProyecto <= 0 || idUsuario <= 0 || dto == null || dto.IdRol <= 0)
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.DatosInvalidos, "Datos no válidos.");

            if (_datos.LeerProyecto(idProyecto) == null || !EstaAsignado(idProyecto, idUsuario))
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            Rol? nuevoRol = _datos.LeerRol(dto.IdRol);
            if (nuevoRol == null)
                return ResultadoOperacion<RolRespuestaDto>.Error(EstadoOperacion.NoEncontrado);

            _datos.AsignacionesProyecto[idProyecto][idUsuario] = dto.IdRol;
            return ResultadoOperacion<RolRespuestaDto>.Exito(MapearRol(nuevoRol));
        }

        public ResultadoOperacion<bool> EliminarUsuario(int idProyecto, int idUsuario)
        {
            if (idProyecto <= 0 || idUsuario <= 0)
                return ResultadoOperacion<bool>.Error(EstadoOperacion.DatosInvalidos, "Los identificadores deben ser mayores que cero.");

            if (_datos.LeerProyecto(idProyecto) == null || !EstaAsignado(idProyecto, idUsuario))
                return ResultadoOperacion<bool>.Error(EstadoOperacion.NoEncontrado);

            _datos.AsignacionesProyecto[idProyecto].Remove(idUsuario);
            return ResultadoOperacion<bool>.SinContenido();
        }

        public ResultadoOperacion<AccesoProyectoDto> ComprobarAcceso(int idProyecto, int idUsuario)
        {
            if (idProyecto <= 0 || idUsuario <= 0)
                return ResultadoOperacion<AccesoProyectoDto>.Error(EstadoOperacion.DatosInvalidos, "Los identificadores deben ser mayores que cero.");

            Proyecto? proyecto = _datos.LeerProyecto(idProyecto);
            Usuario? usuario = _datos.LeerUsuario(idUsuario);
            if (proyecto == null || usuario == null)
                return ResultadoOperacion<AccesoProyectoDto>.Error(EstadoOperacion.NoEncontrado);

            if (!usuario.Activo)
                return ResultadoOperacion<AccesoProyectoDto>.Exito(new AccesoProyectoDto { TieneAcceso = false, Motivo = "El usuario está inactivo." });

            if (!proyecto.EsActivo)
                return ResultadoOperacion<AccesoProyectoDto>.Exito(new AccesoProyectoDto { TieneAcceso = false, Motivo = "El proyecto está inactivo." });

            if (EstaAsignado(idProyecto, idUsuario))
                return ResultadoOperacion<AccesoProyectoDto>.Exito(new AccesoProyectoDto { TieneAcceso = true, Motivo = "Usuario asignado al proyecto." });

            if (proyecto.EsPublico)
                return ResultadoOperacion<AccesoProyectoDto>.Exito(new AccesoProyectoDto { TieneAcceso = true, Motivo = "El proyecto es público." });

            return ResultadoOperacion<AccesoProyectoDto>.Exito(new AccesoProyectoDto { TieneAcceso = false, Motivo = "Usuario sin asignación en proyecto privado." });
        }

        private bool EstaAsignado(int idProyecto, int idUsuario)
        {
            return _datos.AsignacionesProyecto.ContainsKey(idProyecto) &&
                   _datos.AsignacionesProyecto[idProyecto].ContainsKey(idUsuario);
        }

        private static ProyectoRespuestaDto MapearProyecto(Proyecto p)
        {
            return new ProyectoRespuestaDto
            {
                Id = p.Id,
                Nombre = p.Nombre,
                Prefijo = p.Prefijo,
                Descripcion = p.Descripcion,
                EsActivo = p.EsActivo,
                EsPublico = p.EsPublico
            };
        }

        private static UsuarioProyectoDto MapearUsuarioProyecto(Usuario u, Rol r)
        {
            return new UsuarioProyectoDto
            {
                IdUsuario = u.Id,
                Nombre = u.Nombre,
                Apellidos = u.Apellidos,
                Email = u.Email,
                IdRol = r.Id,
                NombreRol = r.Nombre
            };
        }

        private static RolRespuestaDto MapearRol(Rol r)
        {
            return new RolRespuestaDto
            {
                Id = r.Id,
                Nombre = r.Nombre,
                Descripcion = r.Descripcion
            };
        }
    }
}
