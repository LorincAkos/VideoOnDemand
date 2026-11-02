import { WatchState } from "../../enums/WatchState";

export interface EpisodeWatchStateDto {
  episodeId: number;
  state: WatchState | null;
}