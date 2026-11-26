import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { EpisodeAddDto } from '../../shared/dto/episode/EpisodeAddDto';
import { EpisodeDto } from '../../shared/dto/episode/EpisodeDto';
import { EpisodeUpdateDto } from '../../shared/dto/episode/EpisodeUpdateDto';
import { SeasonAddDto } from '../../shared/dto/season/SeasonAddDto';
import { SeasonDto } from '../../shared/dto/season/SeasonDto';
import { SeasonUpdateDto } from '../../shared/dto/season/SeasonUpdateDto';
import { SeriesAddDto } from '../../shared/dto/series/SeriesAddDto';
import { SeriesDto } from '../../shared/dto/series/SeriesDto';
import { SeriesListDto } from '../../shared/dto/series/SeriesListDto';
import { SeriesSearchDto } from '../../shared/dto/series/SeriesSearchDto';
import { SeriesUpdateDto } from '../../shared/dto/series/SeriesUpdateDto';
import { CatalogDto } from '../../shared/dto/catalog/CatalogDto';
import { PagedResultDto } from '../../shared/dto/common/PagedResultDto';

@Injectable({
  providedIn: 'root'
})
export class SeriesService {

  private readonly http = inject(HttpClient);
  private readonly apiUrl = environment.apiUrl;

  //SERIES
  getSeriesById(id: number): Observable<SeriesDto> {
    return this.http.get<SeriesDto>(this.apiUrl + '/Series/GetById/' + id);
  }

  getSeriesRange(seriesSearchDto: SeriesSearchDto): Observable<PagedResultDto<CatalogDto>> {
    return this.http.post<PagedResultDto<CatalogDto>>(
      this.apiUrl + '/Series/GetRange',
      seriesSearchDto,
    );
  }

  getSeriesList(seriesSearch: SeriesSearchDto): Observable<PagedResultDto<SeriesListDto>> {
    return this.http.post<PagedResultDto<SeriesListDto>>(
      this.apiUrl + '/Series/GetList',
      seriesSearch,
    );
  }

  addSeries(dto: SeriesAddDto): Observable<void> {
    return this.http.post<void>(this.apiUrl + '/Series/Add', dto);
  }

  updateSeries(id: number, dto: SeriesUpdateDto): Observable<void> {
    return this.http.put<void>(this.apiUrl + '/Series/Update/' + id, dto);
  }

  deleteSeries(id: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/Series/Delete/' + id);
  }

  //SEASON
  getSeasonById(id: number): Observable<SeasonDto> {
    return this.http.get<SeasonDto>(this.apiUrl + '/Season/GetById/' + id);
  }

  getSeasonRangeBySeriesId(seriesId: number): Observable<SeasonDto[]> {
    return this.http.get<SeasonDto[]>(
      this.apiUrl + '/Season/GetRangeBySeriesId/' + seriesId,
    );
  }

  addSeason(seriesId: number, dto: SeasonAddDto): Observable<void> {
    return this.http.post<void>(
      this.apiUrl + '/Season/Add/' + seriesId,
      dto,
    );
  }

  updateSeason(id: number, dto: SeasonUpdateDto): Observable<void> {
    return this.http.put<void>(this.apiUrl + '/Season/Update/' + id, dto);
  }

  deleteSeason(id: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/Season/Delete/' + id);
  }

  //EPISODE
  getEpisodeById(id: number): Observable<EpisodeDto> {
    return this.http.get<EpisodeDto>(this.apiUrl + '/Episode/GetById/' + id);
  }

  getEpisodeRangeBySeasonId(seasonId: number): Observable<EpisodeDto[]> {
    return this.http.get<EpisodeDto[]>(
      this.apiUrl + '/Episode/GetRangeBySeasonId/' + seasonId,
    );
  }

  addEpisode(seasonId: number, dto: EpisodeAddDto): Observable<void> {
    return this.http.post<void>(
      this.apiUrl + '/Episode/Add/' + seasonId,
      dto,
    );
  }

  updateEpisode(id: number, dto: EpisodeUpdateDto): Observable<void> {
    return this.http.put<void>(this.apiUrl + '/Episode/Update/' + id, dto);
  }

  deleteEpisode(id: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/Episode/Delete/' + id);
  }
}
