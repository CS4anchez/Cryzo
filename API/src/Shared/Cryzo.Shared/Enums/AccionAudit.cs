namespace Cryzo.Shared.Enums
{
    /// <summary>Acciones que se registran en el AuditLog</summary>
    public enum AccionAudit
    {
        Crear = 1,
        Actualizar = 2,
        Eliminar = 3,   // Soft-delete
        Consultar = 4,   // Para operaciones sensibles (descarga de XML/PEM)
        Login = 5,
        Logout = 6,
    }
}
