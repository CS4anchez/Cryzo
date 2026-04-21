namespace Cryzo.Shared.Enums
{
    /// <summary>Estado del job asíncrono de timbrado / cancelación</summary>
    public enum EstatusJob
    {
        Pendiente = 1,   // En cola, esperando ser procesado
        EnProceso = 2,   // El worker lo tomó y está ejecutando
        Completado = 3,   // Finalizó con éxito
        Error = 4,   // Falló; el campo ErrorMensaje tiene el detalle
        Reintentando = 5,   // Falló pero aún tiene reintentos disponibles
    }
}
