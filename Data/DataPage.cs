namespace hypermedia.systems.Data;

public class DataPage<T>
{
    public IReadOnlyList<T> Items { get; set; } = [];

    public int? ContinuationToken { get; set; }
}