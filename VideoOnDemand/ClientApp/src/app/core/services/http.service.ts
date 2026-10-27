import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { SeriesDto } from '../../shared/dto/series/SeriesDto';
import { SeriesAddDto } from '../../shared/dto/series/SeriesAddDto';
import { GenreDto } from '../../shared/dto/genre/GenreDto';
import { MovieDto } from '../../shared/dto/movie/MovieDto';
import { MovieSearchDto } from '../../shared/dto/movie/MovieSearchDto';
import { MovieAddDto } from '../../shared/dto/movie/MovieAddDto';
import { SeriesSearchDto } from '../../shared/dto/series/SeriesSearchDto';
import { MovieUpdateDto } from '../../shared/dto/movie/MovieUpdateDto';
import { SeriesUpdateDto } from '../../shared/dto/series/SeriesUpdateDto';
import { SeasonDto } from '../../shared/dto/season/SeasonDto';
import { SeasonAddDto } from '../../shared/dto/season/SeasonAddDto';
import { SeasonUpdateDto } from '../../shared/dto/season/SeasonUpdateDto';
import { EpisodeDto } from '../../shared/dto/episode/EpisodeDto';
import { EpisodeAddDto } from '../../shared/dto/episode/EpisodeAddDto';
import { EpisodeUpdateDto } from '../../shared/dto/episode/EpisodeUpdateDto';
import { MovieListDto } from '../../shared/dto/movie/MovieListDto';
import { SeriesListDto } from '../../shared/dto/series/SeriesListDto';
import { GenreEditDto } from '../../shared/dto/genre/GenreEditDto';
import { TranscodeQueueDto } from '../../shared/dto/mediaAsset/TranscodeQueueDto';
import { MediaAssetListDto } from '../../shared/dto/mediaAsset/MediaAssetListDto';
import { TranscodeJobDto } from '../../shared/dto/transcodeJob/TranscodeJobDto';

@Injectable({
  providedIn: 'root',
})
export class HttpService {
  private readonly backendUrl = 'https://localhost:7193/api/';
  constructor(private readonly http: HttpClient) {}
  //GENRE
  getGenreRange(): Observable<GenreDto[]> {
    return this.http.get<GenreDto[]>(this.backendUrl + 'Genre/GetRange');
  }

  getGenreById(id:number): Observable<GenreDto> {
    return this.http.get<GenreDto>(this.backendUrl + 'Genre/GetById/' + id);
  }

  addGenre(dto: GenreEditDto) {
    return this.http.post<void>(this.backendUrl + 'Genre/Add', dto);
  }

  updateGenre(id: number, dto: GenreEditDto): Observable<void> {
    return this.http.put<void>(this.backendUrl + 'Genre/Update/' + id, dto);
  }

  deleteGenre(id: number): Observable<void> {
    return this.http.delete<void>(this.backendUrl + 'Genre/Delete/' + id);
  }

  //MOVIE
  getMovieById(id: number): Observable<MovieDto> {
    return this.http.get<MovieDto>(this.backendUrl + 'Movie/GetById/' + id);
  }

  getMovieRange(movieSearch: MovieSearchDto): Observable<MovieDto[]> {
    return this.http.post<MovieDto[]>(
      this.backendUrl + 'Movie/GetRange',
      movieSearch,
    );
  }

  getMovieList(movieSearch: MovieSearchDto): Observable<MovieListDto[]> {
    return this.http.post<MovieListDto[]>(
      this.backendUrl + 'Movie/GetList',
      movieSearch,
    );
  }

  addMovie(dto: MovieAddDto) : Observable<void> {
    return this.http.post<void>(this.backendUrl + 'Movie/Add', dto);
  }

  updateMovie(id: number, dto: MovieUpdateDto): Observable<void> {
    return this.http.put<void>(this.backendUrl + 'Movie/Update/' + id, dto);
  }

  deleteMovie(id: number): Observable<void> {
    return this.http.delete<void>(this.backendUrl + 'Movie/Delete/' + id);
  }

  //SERIES
  getSeriesById(id: number): Observable<SeriesDto> {
    return this.http.get<SeriesDto>(this.backendUrl + 'Series/GetById/' + id);
  }

  getSeriesRange(seriesSearchDto: SeriesSearchDto): Observable<SeriesDto[]> {
    return this.http.post<SeriesDto[]>(
      this.backendUrl + 'Series/GetRange',
      seriesSearchDto,
    );
  }

  getSeriesList(seriesSearch: SeriesSearchDto): Observable<SeriesListDto[]> {
    return this.http.post<SeriesListDto[]>(
      this.backendUrl + 'Series/GetList',
      seriesSearch,
    );
  }

  addSeries(dto: SeriesAddDto): Observable<void> {
    return this.http.post<void>(this.backendUrl + 'Series/Add', dto);
  }

  updateSeries(id: number, dto: SeriesUpdateDto): Observable<void> {
    return this.http.put<void>(this.backendUrl + 'Series/Update/' + id, dto);
  }

  deleteSeries(id: number): Observable<void> {
    return this.http.delete<void>(this.backendUrl + 'Series/Delete/' + id);
  }

  //SEASON
  getSeasonById(id: number): Observable<SeasonDto> {
    return this.http.get<SeasonDto>(this.backendUrl + 'Season/GetById/' + id);
  }

  getSeasonRangeBySeriesId(seriesId: number): Observable<SeasonDto[]> {
    return this.http.get<SeasonDto[]>(
      this.backendUrl + 'Season/GetRangeBySeriesId/' + seriesId,
    );
  }

  addSeason(seriesId: number, dto: SeasonAddDto): Observable<void> {
    return this.http.post<void>(
      this.backendUrl + 'Season/Add/' + seriesId,
      dto,
    );
  }

  updateSeason(id: number, dto: SeasonUpdateDto): Observable<void> {
    return this.http.put<void>(this.backendUrl + 'Season/Update/' + id, dto);
  }

  deleteSeason(id: number): Observable<void> {
    return this.http.delete<void>(this.backendUrl + 'Season/Delete/' + id);
  }

  //EPISODE
  getEpisodeById(id: number): Observable<EpisodeDto> {
    return this.http.get<EpisodeDto>(this.backendUrl + 'Episode/GetById/' + id);
  }

  getEpisodeRangeBySeasonId(seasonId: number): Observable<EpisodeDto[]> {
    return this.http.get<EpisodeDto[]>(
      this.backendUrl + 'Season/GetRangeBySeasonId/' + seasonId,
    );
  }

  addEpisode(seasonId: number, dto: EpisodeAddDto): Observable<void> {
    return this.http.post<void>(
      this.backendUrl + 'Episode/Add/' + seasonId,
      dto,
    );
  }

  updateEpisode(id: number, dto: EpisodeUpdateDto): Observable<void> {
    return this.http.put<void>(this.backendUrl + 'Episode/Update/' + id, dto);
  }

  deleteEpisode(id: number): Observable<void> {
    return this.http.delete<void>(this.backendUrl + 'Episode/Delete/' + id);
  }

  //MEDIAASSET
  getMediaAssetList(): Observable<MediaAssetListDto[]> {
    return this.http.get<MediaAssetListDto[]>(
      this.backendUrl + 'MediaAsset/GetList',
    );
  }

  getTranscodeQueue(): Observable<TranscodeQueueDto[]> {
    return this.http.get<TranscodeQueueDto[]>(
      this.backendUrl + 'TranscodeJob/GetTranscodeQueue',
    );
  }

  forceTranscode(mediaAssetId: number): Observable<number> {
    return this.http.post<number>(
      this.backendUrl + 'MediaAsset/ForcedTranscode/' + mediaAssetId,
      null,
    );
  }

  getTranscodeJobsByMediaAssetId(id:number): Observable<TranscodeJobDto[]>{
    return this.http.get<TranscodeJobDto[]>(this.backendUrl+ 'TranscodeJob/GetLogsByMediaAssetId/' + id);
  }
}
