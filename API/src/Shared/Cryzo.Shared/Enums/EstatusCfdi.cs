namespace Cryzo.Shared.Enums
{
    /// <summary>Estados del ciclo de vida de un CFDI</summary>
    public enum EstatusCfdi
    {
        Borrador = 1,   // Creado pero no enviado al PAC
        EnProceso = 2,   // Enviado al worker, esperando respuesta del PAC
        Timbrado = 3,   // UUID asignado, XML sellado
        EnCancelacion = 4,  // Solicitud de cancelación enviada al SAT
        Cancelado = 5,   // Cancelación confirmada por el SAT
        Error = 6,   // Falló el timbrado o la cancelación
    }
}
