import { EpisodeDto } from './EpidoseDto';

export interface SeasonDto {
  id: number;
  title: string;
  description: string;
  seasonNumber: number;
  episodes: EpisodeDto[];
}
