using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Cancelacion
{
    /// <summary>
    /// Publicado cuando se recibe una solicitud de cancelación de un proveedor
    /// que requiere la aceptación del receptor.
    /// Suscriptores: Notificaciones (alerta al AdminEmpresa).
    /// </summary>
    public sealed record SolicitudCancelacionRecibidaEvent(
        Guid EmpresaId,
        string UuidAfectado,
        string RfcEmisor,
        decimal TotalAfectado,
        DateTime RecibidaEn
    ) : IntegrationEvent;
}
