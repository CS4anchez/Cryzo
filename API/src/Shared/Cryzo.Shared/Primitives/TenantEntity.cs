namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Entidad que pertenece a una empresa específica (tenant).
    /// El DbContext aplica un filtro global automático por EmpresaId
    /// en todas las queries para garantizar el aislamiento de datos.
    /// </summary>
    public abstract class TenantEntity : AuditableEntity
    {
        /// <summary>
        /// Identificador de la empresa propietaria del registro.
        /// Nunca debe establecerse manualmente desde Application;
        /// el CurrentUserService lo inyecta automáticamente.
        /// </summary>
        public Guid EmpresaId { get; set; }
    }
}
