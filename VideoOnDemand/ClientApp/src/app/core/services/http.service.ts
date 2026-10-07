import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { firstValueFrom, Observable } from 'rxjs';
import { SeriesDto } from '../../shared/dto/SeriesDto';
import { SeriesAddDto } from '../../shared/dto/SeriesAddDto';

@Injectable({
  providedIn: 'root',
})
export class HttpService {
  private readonly backendUrl = 'https://localhost:7193/api/';
  constructor(private readonly http: HttpClient) {}

  getSeriesById(id: number): Observable<SeriesDto> {
    return this.http.get<SeriesDto>(this.backendUrl + 'Series/GetById/' + id);
  }

  getSeriesRange(): Observable<SeriesDto[]> {
    return this.http.get<SeriesDto[]>(this.backendUrl + 'Series/GetRange/');
  }

  addSeries(dto: SeriesAddDto){
    return firstValueFrom(this.http.post(this.backendUrl + 'Series/Add',dto))
  }
}
