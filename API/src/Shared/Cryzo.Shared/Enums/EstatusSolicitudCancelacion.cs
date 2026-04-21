namespace Cryzo.Shared.Enums
{
    /// <summary>Estado de la solicitud de cancelación recibida de un proveedor</summary>
    public enum EstatusSolicitudCancelacion
    {
        Pendiente = 1,   // No se ha respondido
        Aceptada = 2,   // El receptor aceptó la cancelación
        Rechazada = 3,   // El receptor rechazó la cancelación
        Expirada = 4,   // Venció el plazo sin respuesta (72 h → cancelación automática)
    }
}
