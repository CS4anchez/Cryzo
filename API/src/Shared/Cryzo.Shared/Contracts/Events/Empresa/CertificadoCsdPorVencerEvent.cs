using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Empresa
{
    /// <summary>
    /// Publicado cuando el certificado CSD de una empresa está por vencer.
    /// Lo genera un job programado del microservicio Empresa.
    /// Suscriptores: Notificaciones.
    /// </summary>
    public sealed record CertificadoCsdPorVencerEvent(
        Guid EmpresaId,
        string RazonSocial,
        string Rfc,
        string NumeroCertificado,
        DateTime FechaVencimiento,
        int DiasRestantes,         // 60, 30 ó 7
        string EmailAdminEmpresa
    ) : IntegrationEvent;
}
