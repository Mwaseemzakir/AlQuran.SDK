namespace AlQuran.SDK.Models;

/// <summary>
/// One page of a larger result set, such as search results.
/// </summary>
/// <typeparam name="T">The item type.</typeparam>
public sealed class PagedResult<T>
{
    /// <summary>
    /// The items on this page.
    /// </summary>
    public IReadOnlyList<T> Items { get; }

    /// <summary>
    /// The 1-based number of this page.
    /// </summary>
    public int PageNumber { get; }

    /// <summary>
    /// The maximum number of items per page.
    /// </summary>
    public int PageSize { get; }

    /// <summary>
    /// The total number of items across all pages.
    /// </summary>
    public int TotalCount { get; }

    /// <summary>
    /// The total number of pages (0 when there are no items).
    /// </summary>
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;

    /// <summary>
    /// Whether a page exists before this one.
    /// </summary>
    public bool HasPreviousPage => PageNumber > 1 && TotalCount > 0;

    /// <summary>
    /// Whether a page exists after this one.
    /// </summary>
    public bool HasNextPage => PageNumber < TotalPages;

    internal PagedResult(IReadOnlyList<T> items, int pageNumber, int pageSize, int totalCount)
    {
        Items = items;
        PageNumber = pageNumber;
        PageSize = pageSize;
        TotalCount = totalCount;
    }

    internal static PagedResult<T> Create(List<T> all, int pageNumber, int pageSize)
    {
        if (pageNumber < 1)
            throw new ArgumentOutOfRangeException(nameof(pageNumber), "Page number must be 1 or greater.");

        if (pageSize < 1 || pageSize > MaxPageSize)
            throw new ArgumentOutOfRangeException(nameof(pageSize), $"Page size must be between 1 and {MaxPageSize}.");

        long skip = (long)(pageNumber - 1) * pageSize;
        var items = skip >= all.Count
            ? new List<T>()
            : all.GetRange((int)skip, Math.Min(pageSize, all.Count - (int)skip));

        return new PagedResult<T>(items, pageNumber, pageSize, all.Count);
    }

    /// <summary>
    /// The largest page size accepted by the paged search methods.
    /// </summary>
    public const int MaxPageSize = 1000;

    /// <inheritdoc />
    public override string ToString() => $"Page {PageNumber} of {TotalPages} ({Items.Count} of {TotalCount} items)";
}
