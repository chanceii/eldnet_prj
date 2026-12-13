namespace helpDesk.ViewModels;

public abstract class PagedResult
{
    public const int DefaultPageSize = 12;

    public int Page { get; init; } = 1;
    public int PageSize { get; init; } = DefaultPageSize;
    public int TotalCount { get; init; }

    public int TotalPages => Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize));
    public bool HasPrevious => Page > 1;
    public bool HasNext => Page < TotalPages;
    public int FirstItem => TotalCount == 0 ? 0 : (Page - 1) * PageSize + 1;
    public int LastItem => Math.Min(Page * PageSize, TotalCount);
    public int ItemsOnPage => TotalCount == 0 ? 0 : LastItem - FirstItem + 1;
}

public class PagedResult<T> : PagedResult
{
    public List<T> Items { get; init; } = new();

    // Counts, clamps the page into range, then fetches only that page
    public static PagedResult<T> From(IQueryable<T> source, int page, int pageSize)
    {
        pageSize = Math.Clamp(pageSize, 1, 100);
        var total = source.Count();
        var totalPages = Math.Max(1, (int)Math.Ceiling(total / (double)pageSize));
        page = Math.Clamp(page, 1, totalPages);

        return new PagedResult<T>
        {
            Page = page,
            PageSize = pageSize,
            TotalCount = total,
            Items = source.Skip((page - 1) * pageSize).Take(pageSize).ToList()
        };
    }
}