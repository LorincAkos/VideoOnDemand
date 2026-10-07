import { EpisodeAddDto } from './EpisodeAddDto';

export interface SeasonAddDto {
  title: string;
  description: string;
  seasonNumber: number;
  episodes: EpisodeAddDto[];
}
