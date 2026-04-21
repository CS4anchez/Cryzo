using Cryzo.Shared.Enums;
using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Notificaciones
{
    /// <summary>
    /// Publicado por cualquier microservicio que necesite disparar una notificación
    /// sin conocer cómo se envía (email, sistema o ambos).
    /// Suscriptor exclusivo: Notificaciones.API.
    /// </summary>
    public sealed record NotificacionRequeridaEvent(
        Guid EmpresaId,
        Guid? UsuarioDestinatarioId,  // null = todos los admins de la empresa
        string Titulo,
        string Cuerpo,
        CanalNotificacion Canal,
        string? EmailDestinatario,      // requerido si Canal == Correo o Ambos
        string TipoNotificacion,       // "TimbradoFallido", "CertificadoPorVencer", etc.
        Dictionary<string, string>? MetaDatos      // datos extra para personalizar la plantilla
    ) : IntegrationEvent;
}
