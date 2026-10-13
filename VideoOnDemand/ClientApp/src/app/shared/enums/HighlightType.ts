export enum HighlightType {
  None = 0,
  New = 1 << 0,
  Hot = 1 << 1,
  Top = 1 << 2,
  NewSeason = 1 << 3,
  NewEpisode = 1 << 4,
  All = None | New | Hot | Top | NewSeason | NewEpisode,
}

export const HighlightTypeText : Partial<Record<HighlightType, string>> = {
  [HighlightType.New] : "New",
  [HighlightType.Hot] : "Hot",
  [HighlightType.Top] : "Top",
  [HighlightType.NewSeason] : "New Season",
  [HighlightType.NewEpisode] : "New Episode",
}