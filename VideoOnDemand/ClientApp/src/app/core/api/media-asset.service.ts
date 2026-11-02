import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { MediaAssetListDto } from '../../shared/dto/mediaAsset/MediaAssetListDto';

@Injectable({
  providedIn: 'root'
})
export class MediaAssetService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/MediaAsset`;

  getMediaAssetList(): Observable<MediaAssetListDto[]> {
    return this.http.get<MediaAssetListDto[]>(
      this.apiUrl + '/GetList',
    );
  }


  forceTranscode(mediaAssetId: number): Observable<number> {
    return this.http.post<number>(
      this.apiUrl + '/ForcedTranscode/' + mediaAssetId,
      null,
    );
  }

  deleteMediaAssetFiles(mediaAssetId: number): Observable<void> {
    return this.http.delete<void>(this.apiUrl + '/DeleteFiles/' + mediaAssetId)
  }
}
