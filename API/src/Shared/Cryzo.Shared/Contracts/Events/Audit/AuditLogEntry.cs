using Cryzo.Shared.Enums;

namespace Cryzo.Shared.Contracts.Events.Audit
{
    /// <summary>
    /// Detalle de un cambio individual dentro de un AuditLogEvent.
    /// </summary>
    public sealed record AuditLogEntry(
        string Servicio,         // "Timbrado", "Empresa", etc.
        string Entidad,          // Nombre de la clase (ej: "Cfdi")
        Guid EntidadId,
        Guid EmpresaId,
        AccionAudit Accion,
        string? DatosAnteriores,  // JSON snapshot antes del cambio (null en Create)
        string? DatosNuevos,      // JSON snapshot después del cambio (null en Delete)
        string RealizadoPor,     // UserId del usuario que ejecutó la acción
        string IpOrigen,
        DateTime RealizadoEn
    );
}
