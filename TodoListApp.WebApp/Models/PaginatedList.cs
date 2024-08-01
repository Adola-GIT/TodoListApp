namespace TodoListApp.WebApp.Models;

public interface IPaginatedList
{
    int PageIndex { get; }
    int TotalPages { get; }
    bool HasPreviousPage { get; }
    bool HasNextPage { get; }
}

public class PaginatedList<T> : List<T>, IPaginatedList
{
    public int PageIndex { get; private set; }
    public int TotalPages { get; private set; }

    public PaginatedList(List<T> items, int count, int pageIndex, int pageSize)
    {
        this.PageIndex = pageIndex;
        this.TotalPages = (int)Math.Ceiling(count / (double)pageSize);

        this.AddRange(items);
    }

    public bool HasPreviousPage => this.PageIndex > 1;
    public bool HasNextPage => this.PageIndex < this.TotalPages;

    public static async Task<PaginatedList<T>> CreateAsync(List<T> source, int pageIndex, int pageSize)
    {
        var count = source.Count;
        var items = source.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
        return await Task.FromResult(new PaginatedList<T>(items, count, pageIndex, pageSize));
    }
}
