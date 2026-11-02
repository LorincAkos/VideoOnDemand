import { WatchState } from "../../enums/WatchState";
import { EpisodeWatchStateDto } from "./EpisdoeWatchStateDto";

export interface SeriesWatchStateDto {
  state: WatchState | null;
  lastWatchedEpisodeId: number | null;
  episodes: EpisodeWatchStateDto[];
}