export enum HighlightType {
  None = 0,
  New = 1,
  Hot = 2,
  Top = 3,
  NewSeason = 4,
  NewEpisode = 5,
  All = None | New | Hot | Top | NewSeason | NewEpisode,
}

export const HighlightTypeText : Partial<Record<HighlightType, string>> = {
  [HighlightType.New] : "New",
  [HighlightType.Hot] : "Hot",
  [HighlightType.Top] : "Top",
  [HighlightType.NewSeason] : "New Season",
  [HighlightType.NewEpisode] : "New Episode",
}