namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Representa el resultado de una operación que puede fallar sin lanzar excepción.
    /// Todos los Command Handlers devuelven Result o Result&lt;T&gt;.
    /// </summary>
    public class Result
    {
        protected Result(bool isSuccess, string? error)
        {
            if (isSuccess && error is not null)
                throw new InvalidOperationException("Un resultado exitoso no puede tener error.");
            if (!isSuccess && string.IsNullOrWhiteSpace(error))
                throw new InvalidOperationException("Un resultado fallido debe incluir un mensaje de error.");

            IsSuccess = isSuccess;
            Error = error;
        }

        public bool IsSuccess { get; }
        public bool IsFailure => !IsSuccess;
        public string? Error { get; }

        public static Result Success() => new(true, null);
        public static Result Failure(string error) => new(false, error);

        // Conversión implícita desde bool para casos simples
        public static implicit operator Result(bool success)
            => success ? Success() : Failure("Operación fallida.");
    }

    /// <summary>
    /// Resultado tipado que encapsula un valor en caso de éxito.
    /// </summary>
    public sealed class Result<T> : Result
    {
        private readonly T? _value;

        private Result(bool isSuccess, T? value, string? error)
            : base(isSuccess, error)
        {
            _value = value;
        }

        /// <summary>
        /// Valor del resultado. Lanza excepción si el resultado es fallido.
        /// </summary>
        public T Value => IsSuccess
            ? _value!
            : throw new InvalidOperationException("No se puede acceder al valor de un resultado fallido.");

        public static Result<T> Success(T value) => new(true, value, null);
        public static new Result<T> Failure(string error) => new(false, default, error);

        // Permite retornar un T directamente donde se espera Result<T>
        public static implicit operator Result<T>(T value) => Success(value);
    }
}
