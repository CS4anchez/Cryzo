namespace Cryzo.Shared.Interfaces
{
    /// <summary>
    /// Abstracción de DateTime para hacer el código testeable de forma determinista.
    /// En producción devuelve DateTime.UtcNow.
    /// En tests se inyecta un mock que devuelve una fecha fija.
    /// 
    /// NUNCA usar DateTime.UtcNow directamente en Application o Domain;
    /// siempre inyectar esta interfaz.
    /// </summary>
    public interface IDateTimeService
    {
        /// <summary>Fecha y hora actual en UTC.</summary>
        DateTime UtcNow { get; }

        /// <summary>Solo la fecha actual en UTC (sin componente de hora).</summary>
        DateOnly TodayUtc => DateOnly.FromDateTime(UtcNow);
    }
}
