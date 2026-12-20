namespace Api.Dtos
{
    public class ProyectoRespuestaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Prefijo { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
        public bool EsActivo { get; set; }
        public bool EsPublico { get; set; }
    }

    public class UsuarioProyectoDto
    {
        public int IdUsuario { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellidos { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int IdRol { get; set; }
        public string NombreRol { get; set; } = string.Empty;
    }

    public class RolRespuestaDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Descripcion { get; set; } = string.Empty;
    }

    public class AsignarUsuarioProyectoDto
    {
        public int IdUsuario { get; set; }
        public int IdRol { get; set; }
    }

    public class ModificarRolProyectoDto
    {
        public int IdRol { get; set; }
    }

    public class AccesoProyectoDto
    {
        public bool TieneAcceso { get; set; }
        public string Motivo { get; set; } = string.Empty;
    }
}
