namespace Cryzo.Shared.Primitives
{
    /// <summary>
    /// Respuesta paginada estándar para todos los endpoints de listado.
    /// </summary>
    public sealed class PagedResult<T>
    {
        public IReadOnlyList<T> Items { get; }
        public int Page { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasNext => Page < TotalPages;
        public bool HasPrev => Page > 1;

        public PagedResult(IReadOnlyList<T> items, int page, int pageSize, int totalCount)
        {
            Items = items;
            Page = page;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        /// <summary>
        /// Transforma los ítems de la página sin recalcular la paginación.
        /// Útil para mapear entidades a DTOs en los query handlers.
        /// </summary>
        public PagedResult<TOut> Map<TOut>(Func<T, TOut> selector)
            => new(Items.Select(selector).ToList(), Page, PageSize, TotalCount);

        public static PagedResult<T> Empty(int page, int pageSize)
            => new([], page, pageSize, 0);
    }

    /// <summary>
    /// Parámetros de paginación reutilizados en todas las queries de listado.
    /// </summary>
    public sealed record PaginationParams
    {
        public int Page { get; init; } = 1;
        public int PageSize { get; init; } = 20;

        // Cantidad de registros a saltar — para el Skip() de EF Core
        public int Skip => (Page - 1) * PageSize;

        public static PaginationParams Default => new();
    }
}
