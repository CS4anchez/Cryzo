namespace Cryzo.Shared.Interfaces
{
    /// <summary>
    /// Expone la identidad del usuario autenticado en el contexto de la petición.
    /// Se implementa en cada API leyendo los claims del JWT mediante IHttpContextAccessor.
    /// Application nunca referencia HttpContext directamente — solo esta interfaz.
    /// </summary>
    public interface ICurrentUserService
    {
        /// <summary>Id del usuario autenticado (claim "sub").</summary>
        Guid UserId { get; }

        /// <summary>Id de la empresa activa del usuario (claim "empresa_id").</summary>
        Guid EmpresaId { get; }

        /// <summary>Nombre completo del usuario para los campos de auditoría.</summary>
        string NombreCompleto { get; }

        /// <summary>Email del usuario.</summary>
        string Email { get; }

        /// <summary>Rol activo del usuario (claim "role").</summary>
        string Rol { get; }

        /// <summary>
        /// Verifica si el usuario tiene un permiso específico.
        /// Los permisos se almacenan como claims "permission" en el token.
        /// </summary>
        bool TienePermiso(string permiso);

        /// <summary>Indica si hay un usuario autenticado en el contexto actual.</summary>
        bool EstaAutenticado { get; }
    }
}
