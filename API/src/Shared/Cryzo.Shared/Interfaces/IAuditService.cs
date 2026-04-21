using Cryzo.Shared.Enums;

namespace Cryzo.Shared.Interfaces
{
    /// <summary>
    /// Contrato para registrar entradas manuales en el log de auditoría.
    /// Las operaciones CRUD se auditan automáticamente vía interceptor de EF Core;
    /// este servicio se usa para acciones que no pasan por el DbContext
    /// (ej: login, descarga de XML, consulta de estatus SAT).
    /// </summary>
    public interface IAuditService
    {
        /// <summary>
        /// Registra una acción de auditoría sin entidad asociada
        /// (ej: login exitoso, logout).
        /// </summary>
        Task RegistrarAsync(
            AccionAudit accion,
            string descripcion,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Registra una acción sobre una entidad específica
        /// (ej: descarga de XML del CFDI con Id X).
        /// </summary>
        Task RegistrarAsync(
            AccionAudit accion,
            string entidad,
            Guid entidadId,
            string descripcion,
            CancellationToken cancellationToken = default);
    }
}
