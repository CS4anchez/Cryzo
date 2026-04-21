using System.Text.RegularExpressions;

namespace Cryzo.Shared.Helpers
{
    /// <summary>
    /// Validador de RFC mexicano conforme al formato definido por el SAT.
    /// Soporta RFC de personas físicas (13 caracteres) y morales (12 caracteres).
    /// </summary>
    public static partial class RfcValidator
    {
        // Persona Moral:  3 letras + 6 dígitos fecha + 3 homoclave
        // Persona Física: 4 letras + 6 dígitos fecha + 3 homoclave
        [GeneratedRegex(@"^[A-ZÑ&]{3,4}\d{6}[A-Z0-9]{3}$", RegexOptions.IgnoreCase)]
        private static partial Regex RfcRegex();

        // RFC genérico del SAT para operaciones con público en general
        private const string RfcPublicoEnGeneral = "XAXX010101000";

        // RFC genérico para operaciones con extranjeros
        private const string RfcExtranjero = "XEXX010101000";

        /// <summary>
        /// Valida el formato de un RFC.
        /// No verifica existencia en el padrón del SAT.
        /// </summary>
        public static bool EsValido(string? rfc)
        {
            if (string.IsNullOrWhiteSpace(rfc)) return false;

            var rfcNormalizado = rfc.Trim().ToUpperInvariant();

            // Aceptar RFCs genéricos del SAT
            if (rfcNormalizado is RfcPublicoEnGeneral or RfcExtranjero)
                return true;

            return RfcRegex().IsMatch(rfcNormalizado);
        }

        /// <summary>
        /// Indica si el RFC corresponde a una persona moral (12 caracteres).
        /// </summary>
        public static bool EsPersonaMoral(string rfc)
            => EsValido(rfc) && rfc.Trim().Length == 12;

        /// <summary>
        /// Indica si el RFC corresponde a una persona física (13 caracteres).
        /// </summary>
        public static bool EsPersonaFisica(string rfc)
            => EsValido(rfc) && rfc.Trim().Length == 13;

        /// <summary>
        /// Normaliza el RFC a mayúsculas y sin espacios.
        /// Lanza excepción si el formato es inválido.
        /// </summary>
        public static string Normalizar(string rfc)
        {
            var normalizado = rfc?.Trim().ToUpperInvariant()
                ?? throw new ArgumentNullException(nameof(rfc));

            if (!EsValido(normalizado))
                throw new ArgumentException($"El RFC '{rfc}' no tiene un formato válido.", nameof(rfc));

            return normalizado;
        }
    }
}
