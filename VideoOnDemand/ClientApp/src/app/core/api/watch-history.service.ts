import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { PagedResultDto } from '../../shared/dto/common/PagedResultDto';
import { MovieWatchStateDto } from '../../shared/dto/watchHistory/MovieWatchStateDto';
import { SeriesWatchStateDto } from '../../shared/dto/watchHistory/SeriesWatchStateDto';
import { WatchListItemDto } from '../../shared/dto/watchHistory/WatchListItemDto';
import { WatchListSearchDto } from '../../shared/dto/watchHistory/WatchListSearchDto';
import { WatchProgressDto } from '../../shared/dto/watchHistory/WatchProgressDto';
import { WatchProgressUpdateDto } from '../../shared/dto/watchHistory/WatchProgressUpdateDto';
import { WatchState } from '../../shared/enums/WatchState';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class WatchHistoryService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/WatchHistory`;

  getMovieState(movieId: number) {
    return this.http.get<MovieWatchStateDto>(
      `${this.apiUrl}/movies/${movieId}/state`,
    );
  }

  getSeriesState(seriesId: number) {
    return this.http.get<SeriesWatchStateDto>(
      `${this.apiUrl}/series/${seriesId}/state`,
    );
  }

  getProgress(mediaAssetId: number) {
    return this.http.get<WatchProgressDto>(
      `${this.apiUrl}/media-assets/${mediaAssetId}/progress`,
    );
  }

  setMovieState(movieId: number, state: WatchState) {
    return this.http.put<void>(
      `${this.apiUrl}/movies/${movieId}/state`,
      { state },
    );
  }

  setSeriesState(seriesId: number, state: WatchState) {
    return this.http.put<void>(
      `${this.apiUrl}/series/${seriesId}/state`,
      { state },
    );
  }

  saveProgress(
    mediaAssetId: number,
    progress: WatchProgressUpdateDto,
  ) {
    return this.http.put<void>(
      `${this.apiUrl}/media-assets/${mediaAssetId}/progress`,
      progress,
    );
  }

  getRange(search: WatchListSearchDto) {
    const params = new HttpParams()
      .set('state', search.state)
      .set('pageIndex', search.pageIndex)
      .set('pageSize', search.pageSize);

    return this.http.get<PagedResultDto<WatchListItemDto>>(
      this.apiUrl,
      { params },
    );
  }
}
