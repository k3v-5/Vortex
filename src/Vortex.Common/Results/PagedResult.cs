namespace Vortex.Common.Results;

public class PagedResult<T>
{
    public IReadOnlyList<T> Items { get; init; } = Array.Empty<T>();
    public int PageIndex { get; init; }
    public int PageSize { get; init; }
    public int TotalCount { get; init; }
    public int TotalPages => PageSize > 0 ? (int)Math.Ceiling((double)TotalCount / PageSize) : 0;
    public bool HasPreviousPage => PageIndex > 1;
    public bool HasNextPage => PageIndex < TotalPages;

    public PagedResult() { }

    public PagedResult(IReadOnlyList<T> items, int totalCount, int pageIndex, int pageSize)
    {
        Items = items;
        TotalCount = totalCount;
        PageIndex = Math.Max(1, pageIndex);
        PageSize = Math.Max(1, pageSize);
    }

    public static PagedResult<T> Create(IReadOnlyList<T> items, int totalCount, int pageIndex, int pageSize)
        => new(items, totalCount, pageIndex, pageSize);

    public static PagedResult<T> Empty(int pageIndex = 1, int pageSize = 20)
        => new(Array.Empty<T>(), 0, pageIndex, pageSize);
}
