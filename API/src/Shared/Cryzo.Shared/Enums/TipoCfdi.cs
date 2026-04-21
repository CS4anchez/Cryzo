namespace Cryzo.Shared.Enums
{
    /// <summary>Tipos de comprobante fiscal CFDI 4.0</summary>
    public enum TipoCfdi
    {
        Ingreso = 1,   // I — facturas de venta, honorarios, arrendamiento
        Egreso = 2,   // E — notas de crédito, devoluciones
        Traslado = 3,   // T — traslado de mercancías (incluye Carta Porte)
        Nomina = 4,   // N — comprobante de nómina 1.2
        Pago = 5,   // P — complemento de recepción de pagos (REP)
    }
}
