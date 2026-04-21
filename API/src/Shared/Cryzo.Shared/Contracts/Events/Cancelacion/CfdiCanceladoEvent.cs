using Cryzo.Shared.Enums;
using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Cancelacion
{
    /// <summary>
    /// Publicado cuando el SAT confirma la cancelación de un CFDI.
    /// Suscriptores: Notificaciones, Audit, Buzon (para actualizar CFDIs recibidos).
    /// </summary>
    public sealed record CfdiCanceladoEvent(
        Guid CfdiId,
        Guid EmpresaId,
        string Uuid,
        MotivoCancelacion Motivo,
        string? UuidSustituto,
        string RfcEmisor,
        DateTime CanceladoEn
    ) : IntegrationEvent;
}
