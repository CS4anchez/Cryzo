using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Audit
{
    /// <summary>
    /// Publicado por el interceptor de EF Core de cada microservicio
    /// después de persistir cambios en entidades auditables.
    /// Suscriptor exclusivo: Audit.API (escribe en cfdi_audit.AuditLogs).
    /// </summary>
    public sealed record AuditLogEvent(
        IReadOnlyList<AuditLogEntry> Entradas
    ) : IntegrationEvent;
}
