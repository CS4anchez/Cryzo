using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Empresa
{
    /// <summary>
    /// Publicado cuando se da de alta una nueva empresa en el sistema.
    /// Suscriptores: Identity (crear rol AdminEmpresa), Audit.
    /// </summary>
    public sealed record EmpresaCreadaEvent(
        Guid EmpresaId,
        string RazonSocial,
        string Rfc,
        string RegimenFiscal,
        Guid CreadoPorUsuarioId,
        DateTime CreadaEn
    ) : IntegrationEvent;
}
