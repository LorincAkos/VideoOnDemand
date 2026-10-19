import { EpisodeDto } from '../episode/EpisodeDto';

export interface SeasonDto {
  id: number;
  title: string;
  description: string;
  seasonNumber: number;
  episodes: EpisodeDto[];
}
