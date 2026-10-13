import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { SeriesDto } from '../../shared/dto/SeriesDto';
import { SeriesAddDto } from '../../shared/dto/SeriesAddDto';
import { GenreDto } from '../../shared/dto/GenreDto';
import { MovieDto } from '../../shared/dto/MovieDto';
import { MovieSearchDto } from '../../shared/dto/MovieSearchDto';
import { MovieAddDto } from '../../shared/dto/MovieAddDto';

@Injectable({
  providedIn: 'root',
})
export class HttpService {
  private readonly backendUrl = 'https://localhost:7193/api/';
  constructor(private readonly http: HttpClient) {}
  //GENRE
  getGenreRange(): Observable<GenreDto[]>{
    return this.http.get<GenreDto[]>(this.backendUrl + 'GenreContoller/GetRange')
  }

  //SERIES
  getSeriesById(id: number): Observable<SeriesDto> {
    return this.http.get<SeriesDto>(this.backendUrl + 'Series/GetById/' + id);
  }

  getSeriesRange(): Observable<SeriesDto[]> {
    return this.http.get<SeriesDto[]>(this.backendUrl + 'Series/GetRange');
  }

  addSeries(dto: SeriesAddDto){
    return firstValueFrom(this.http.post(this.backendUrl + 'Series/Add',dto))
  }

  //MOVIE
  getMovieById(id: number): Observable<MovieDto> {
    return this.http.get<MovieDto>(this.backendUrl + 'Movie/GetById/' + id);
  }

  getMovieRange(movieSearch: MovieSearchDto): Observable<MovieDto[]> {
    return this.http.post<MovieDto[]>(this.backendUrl + 'Movie/GetRange',movieSearch);
  }

  addMovie(dto: MovieAddDto){
    return firstValueFrom(this.http.post(this.backendUrl + 'Movie/Add',dto))
  }

  deleteMovie(id:number): Observable<void>{
    return this.http.delete<void>(this.backendUrl + 'Movie/Delete/' + id)
  }

}
