import { EpisodeAddDto } from '../../../../shared/dto/episode/EpisodeAddDto';
import { EpisodeUpdateDto } from '../../../../shared/dto/episode/EpisodeUpdateDto';
import { SeasonAddDto } from '../../../../shared/dto/season/SeasonAddDto';
import { SeasonUpdateDto } from '../../../../shared/dto/season/SeasonUpdateDto';
import { SeriesAddDto } from '../../../../shared/dto/series/SeriesAddDto';
import { SeriesUpdateDto } from '../../../../shared/dto/series/SeriesUpdateDto';
import { formatDate } from '../../../../shared/utils/utils';
import {
  EpisodeFormValue,
  SeasonFormValue,
  SeriesFormValue,
} from './series-form.types';

export function seriesFormtoSeriesAddDto(form: SeriesFormValue): SeriesAddDto {
  return {
    title: form.title,
    description: form.description,
    imageUrl: form.imageUrl,
    releaseDate: formatDate(form.releaseDate),
    highlight: form.highlight,
    genreNames: form.genreNames,
    seasons: form.seasons.map((s) => seasonFormToSeasonAddDto(s)),
  };
}

export function seasonFormToSeasonAddDto(form: SeasonFormValue): SeasonAddDto {
  return {
    title: form.title,
    description: form.description,
    seasonNumber: form.seasonNumber,
    episodes: form.episodes.map((e) => episodeFormToEpisodeAddDto(e)),
  };
}

export function episodeFormToEpisodeAddDto(
  form: EpisodeFormValue,
): EpisodeAddDto {
  return {
    title: form.title,
    episodeNumber: form.episodeNumber,
    description: form.description,
    durationInSeconds: form.durationInSeconds,
  };
}

export function seriesFormToSeriesUpdateDto(
  form: SeriesFormValue,
): SeriesUpdateDto {
  return {
    title: form.title,
    description: form.description,
    imageUrl: form.imageUrl,
    releaseDate: formatDate(form.releaseDate),
    highlight: form.highlight,
    genreNames: form.genreNames,
  };
}

export function seasonFormToSeasonUpdateDto(
  form: SeasonFormValue,
): SeasonUpdateDto {
  return {
    title: form.title,
    description: form.description,
    seasonNumber: form.seasonNumber,
  };
}

export function episodeFormToEpisodeUpdateDto(
  form: EpisodeFormValue,
): EpisodeUpdateDto {
  return {
    title: form.title,
    episodeNumber: form.episodeNumber,
    description: form.description,
    durationInSeconds: form.durationInSeconds,
  };
}
