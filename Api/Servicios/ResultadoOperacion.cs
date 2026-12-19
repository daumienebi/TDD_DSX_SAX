namespace Api.Servicios
{
    public enum EstadoOperacion
    {
        Ok,
        Creado,
        SinContenido,
        DatosInvalidos,
        NoEncontrado,
        Conflicto,
        NoAutorizado
    }

    public class ResultadoOperacion<T>
    {
        public EstadoOperacion Estado { get; init; }
        public T? Datos { get; init; }
        public string? Mensaje { get; init; }

        public static ResultadoOperacion<T> Exito(T datos, EstadoOperacion estado = EstadoOperacion.Ok)
            => new() { Estado = estado, Datos = datos };

        public static ResultadoOperacion<T> SinContenido()
            => new() { Estado = EstadoOperacion.SinContenido };

        public static ResultadoOperacion<T> Error(EstadoOperacion estado, string? mensaje = null)
            => new() { Estado = estado, Mensaje = mensaje };
    }
}
