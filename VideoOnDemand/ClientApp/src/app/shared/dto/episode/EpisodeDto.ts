export interface EpisodeDto {
  id: number;
  title: string;
  episodeNumber: number;
  description: string;
  durationInSeconds: number;

  mediaAssetId: number;
  hasRawVideo: boolean;
}
