import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { CatalogDto } from '../../shared/dto/catalog/CatalogDto';
import { PagedResultDto } from '../../shared/dto/common/PagedResultDto';
import { MovieAddDto } from '../../shared/dto/movie/MovieAddDto';
import { MovieDto } from '../../shared/dto/movie/MovieDto';
import { MovieListDto } from '../../shared/dto/movie/MovieListDto';
import { MovieSearchDto } from '../../shared/dto/movie/MovieSearchDto';
import { MovieUpdateDto } from '../../shared/dto/movie/MovieUpdateDto';

@Injectable({
  providedIn: 'root'
})
export class MovieService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Movie`;

  getMovieById(id: number): Observable<MovieDto> {
    return this.http.get<MovieDto>(this.apiUrl + '/GetById/' + id);
  }

  getMovieByMediaAssetId(id: number): Observable<MovieDto> {
    return this.http.get<MovieDto>(this.apiUrl + '/GetByMediaAssetId/' + id);
  }

  getMovieRange(movieSearch: MovieSearchDto): Observable<PagedResultDto<CatalogDto>> {
    return this.http.post<PagedResultDto<CatalogDto>>(
      this.apiUrl + '/GetRange',
      movieSearch,
    );
  }

  getMovieList(movieSearch: MovieSearchDto): Observable<MovieListDto[]> {
    return this.http.post<MovieListDto[]>(
      this.apiUrl + '/GetList',
      movieSearch,
    );
  }

  addMovie(dto: MovieAddDto): Observable<void> {
    return this.http.post<void>(this.apiUrl + '/Add', dto);
  }

  updateMovie(id: number, dto: MovieUpdateDto): Observable<void> {
    return this.http.put<void>(this.apiUrl + '/Update/' + id, dto);
  }

  deleteMovie(id: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/Delete/' + id);
  }
}
