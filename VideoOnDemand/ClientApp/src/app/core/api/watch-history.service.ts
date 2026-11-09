import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { PagedResultDto } from '../../shared/dto/common/PagedResultDto';
import { MovieWatchStateDto } from '../../shared/dto/watchHistory/MovieWatchStateDto';
import { SeriesWatchStateDto } from '../../shared/dto/watchHistory/SeriesWatchStateDto';
import { WatchListSearchDto } from '../../shared/dto/watchHistory/WatchListSearchDto';
import { WatchProgressDto } from '../../shared/dto/watchHistory/WatchProgressDto';
import { WatchProgressUpdateDto } from '../../shared/dto/watchHistory/WatchProgressUpdateDto';
import { WatchState } from '../../shared/enums/WatchState';
import { environment } from '../../../environments/environment';
import { CatalogDto } from '../../shared/dto/catalog/CatalogDto';
import { Observable } from 'rxjs';
import { observableToBeFn } from 'rxjs/internal/testing/TestScheduler';

@Injectable({
  providedIn: 'root'
})
export class WatchHistoryService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/WatchHistory`;

  getMovieState(movieId: number) : Observable<MovieWatchStateDto> {
    return this.http.get<MovieWatchStateDto>(
      `${this.apiUrl}/movies/${movieId}/state`,
    );
  }

  getSeriesState(seriesId: number): Observable<SeriesWatchStateDto> {
    return this.http.get<SeriesWatchStateDto>(
      `${this.apiUrl}/series/${seriesId}/state`,
    );
  }

  getProgress(mediaAssetId: number): Observable<WatchProgressDto> {
    return this.http.get<WatchProgressDto>(
      `${this.apiUrl}/media-assets/${mediaAssetId}/progress`,
    );
  }

  setMovieState(movieId: number, state: WatchState): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/movies/${movieId}/state`,
      { state },
    );
  }

  setSeriesState(seriesId: number, state: WatchState): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/series/${seriesId}/state`,
      { state },
    );
  }

  saveProgress(
    mediaAssetId: number,
    progress: WatchProgressUpdateDto,
  ): Observable<void> {
    return this.http.put<void>(
      `${this.apiUrl}/media-assets/${mediaAssetId}/progress`,
      progress,
    );
  }

  getRange(search: WatchListSearchDto): Observable<PagedResultDto<CatalogDto>> {
    const params = new HttpParams()
      .set('state', search.state)
      .set('pageIndex', search.pageIndex)
      .set('pageSize', search.pageSize);

    return this.http.post<PagedResultDto<CatalogDto>>(
      this.apiUrl,
      search,
    );
  }
}
