namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Raíz de todas las entidades del sistema.
    /// Define el identificador único global.
    /// </summary>
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; } = Guid.NewGuid();
        
        public override bool Equals(object? obj)
        {
            if (obj is not BaseEntity other) return false;
            if (ReferenceEquals(this, other)) return true;
            if (GetType() != other.GetType()) return false;
            return Id == other.Id;
        }

        public override int GetHashCode() => Id.GetHashCode();

        public static bool operator ==(BaseEntity? left, BaseEntity? right)
            => left?.Equals(right) ?? right is null;

        public static bool operator !=(BaseEntity? left, BaseEntity? right)
            => !(left == right);
    }

}
