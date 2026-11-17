namespace Application.Models.QueryResults
{
    public sealed record FilteredMediaResult<T>(List<T> FilteredItems, int TotalCount);

}
