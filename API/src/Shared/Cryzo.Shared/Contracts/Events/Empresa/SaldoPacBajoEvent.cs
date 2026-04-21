using Cryzo.Shared.Primitives;

namespace Cryzo.Shared.Contracts.Events.Empresa
{
    /// <summary>
    /// Publicado cuando el saldo de folios de un PAC baja del umbral configurado.
    /// Suscriptores: Notificaciones.
    /// </summary>
    public sealed record SaldoPacBajoEvent(
        Guid EmpresaId,
        string RazonSocial,
        string PacNombre,
        int SaldoActual,
        int UmbralConfigurado,
        string EmailAdminEmpresa
    ) : IntegrationEvent;
}
