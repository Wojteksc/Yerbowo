namespace Yerbowo.Application.Common;

public class PagedList<T> : List<T>
{
	public int PageNumber { get; init; }
	public int PageSize { get; init; }
	public int TotalPages { get; init; }
	public int TotalCount { get; init; }

	private PagedList(List<T> items, int count, int pageNumber, int pageSize)
	{
		PageSize = pageSize;
		PageNumber = pageNumber;
		TotalPages = (int)Math.Ceiling(count / (double)pageSize);
		TotalCount = count;
		AddRange(items);
	}

	public static PagedList<T> Create(List<T> items, int count, int pageNumber, int pageSize)
	{
		return new PagedList<T>(items, count, pageNumber, pageSize);
	}

	public static async Task<PagedList<T>> CreateAsync(
		IQueryable<T> source, int pageNumber, int pageSize, CancellationToken cancellationToken)
	{
		var offset = checked((pageNumber - 1) * pageSize);
		var count = await source.CountAsync(cancellationToken);
		var items = await source.Skip(offset).Take(pageSize).ToListAsync(cancellationToken);

		return new PagedList<T>(items, count, pageNumber, pageSize);
	}
}
