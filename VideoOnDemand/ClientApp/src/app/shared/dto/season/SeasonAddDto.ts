import { EpisodeAddDto } from '../episode/EpisodeAddDto';

export interface SeasonAddDto {
  title: string;
  description: string;
  seasonNumber: number;
  episodes: EpisodeAddDto[];
}
