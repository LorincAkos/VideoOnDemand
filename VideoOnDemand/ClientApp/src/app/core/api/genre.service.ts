import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { environment } from '../../../environments/environment';
import { Observable } from 'rxjs';
import { GenreDto } from '../../shared/dto/genre/GenreDto';
import { GenreEditDto } from '../../shared/dto/genre/GenreEditDto';

@Injectable({
  providedIn: 'root'
})
export class GenreService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Genre`;

  getGenreRange(): Observable<GenreDto[]> {
    return this.http.get<GenreDto[]>(this.apiUrl + '/GetRange');
  }

  getGenreById(id: number): Observable<GenreDto> {
    return this.http.get<GenreDto>(this.apiUrl + '/GetById/' + id);
  }

  addGenre(dto: GenreEditDto): Observable<void> {
    return this.http.post<void>(this.apiUrl + '/Add', dto);
  }

  updateGenre(id: number, dto: GenreEditDto): Observable<void> {
    return this.http.put<void>(this.apiUrl + '/Update/' + id, dto);
  }

  deleteGenre(id: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/Delete/' + id);
  }
}
