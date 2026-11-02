import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { TranscodeQueueDto } from '../../shared/dto/mediaAsset/TranscodeQueueDto';
import { TranscodeJobDto } from '../../shared/dto/transcodeJob/TranscodeJobDto';

@Injectable({
  providedIn: 'root'
})
export class TranscodeJobService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/TranscodeJob`;

  getTranscodeQueue(): Observable<TranscodeQueueDto[]> {
    return this.http.get<TranscodeQueueDto[]>(
      this.apiUrl + '/GetTranscodeQueue',
    );
  }
  getTranscodeJobsByMediaAssetId(id: number): Observable<TranscodeJobDto[]> {
    return this.http.get<TranscodeJobDto[]>(this.apiUrl + '/GetLogsByMediaAssetId/' + id);
  }
}
