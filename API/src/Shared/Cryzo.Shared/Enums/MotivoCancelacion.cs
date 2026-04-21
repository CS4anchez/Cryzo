namespace Cryzo.Shared.Enums
{
    /// <summary>Motivos de cancelación definidos por el SAT (Regla 2.7.1.3 RMF)</summary>
    public enum MotivoCancelacion
    {
        ComprobanteConErroresSinRelacion = 1,    // 01
        ComprobanteConErroresConRelacion = 2,    // 02 — requiere UUID sustituto
        NoSeRealizoLaOperacion = 3,    // 03
        OperacionNominativaRelacionada = 4,    // 04
    }
}
