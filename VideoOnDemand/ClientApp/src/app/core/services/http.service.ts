import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { SeriesDto } from '../../shared/dto/SeriesDto';

@Injectable({
  providedIn: 'root',
})
export class HttpService {
  backendUrl = 'https://localhost:7193/api/';
  constructor(private readonly http: HttpClient) {}

  getSeriesById(id: number): Observable<SeriesDto> {
    return this.http.get<SeriesDto>(this.backendUrl + 'Series/GetById/' + id);
  }
}
