using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Timbrado
{
    /// <summary>
    /// Publicado por Timbrado.API cuando un intento de timbrado falla
    /// después de agotar los reintentos configurados.
    /// Suscriptores: Notificaciones, Audit.
    /// </summary>
    public sealed record CfdiTimbradoFallidoEvent(
        Guid CfdiId,
        Guid EmpresaId,
        string ErrorCodigo,
        string ErrorDescripcion,
        string PacNombre,
        int IntentosRealizados,
        DateTime FalloEn
    ) : IntegrationEvent;
}
