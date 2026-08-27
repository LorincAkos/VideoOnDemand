namespace VideoOnDemand.Models.Enums
{
    public enum HighlightType
    {
        None = 0,
        New = 1,
        Hot = 2,
        Top = 3,
        NewSeason = 4,
        NewEpisode = 5,
        All = None | New | Hot | Top | NewSeason | NewEpisode,
    }
}
