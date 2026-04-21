namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Clase base para todos los integration events que cruzan la frontera
    /// de un microservicio a través del event bus.
    /// 
    /// Regla: ningún servicio conoce la implementación del suscriptor;
    /// solo publica el evento y sigue su camino.
    /// </summary>
    public abstract record IntegrationEvent
    {
        /// <summary>Identificador único del evento para deduplicación.</summary>
        public Guid EventId { get; init; } = Guid.NewGuid();

        /// <summary>Momento exacto en que se generó el evento (UTC).</summary>
        public DateTime OcurredOn { get; init; } = DateTime.UtcNow;

        /// <summary>Nombre del microservicio que publicó el evento.</summary>
        public string EventSource { get; init; } = string.Empty;

        /// <summary>Versión del esquema del evento — permite evolución sin romper suscriptores.</summary>
        public int SchemaVersion { get; init; } = 1;
    }
}
