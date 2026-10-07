namespace VideoOnDemand.Models.Enums
{
    [Flags]
    public enum HighlightType
    {
        None = 0,
        New = 1 << 0,
        Hot = 1 << 1,
        Top = 1 << 2,
        NewSeason = 1 << 3,
        NewEpisode = 1 << 4,
        All = None | New | Hot | Top | NewSeason | NewEpisode,
    }
}
