namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Entidad con campos de auditoría completos.
    /// El interceptor de EF Core llena estos campos automáticamente
    /// en cada operación de Create / Update / Delete (soft-delete).
    /// </summary>
    public abstract class AuditableEntity : BaseEntity
    {
        public string CreatedBy { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? DeletedBy { get; set; }
        public DateTime? DeletedAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
