import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, defer, throwError, switchMap, concat, of, from, concatMap, map, retry, timer } from 'rxjs';
import { UploadCompleteResponseDto } from '../../shared/dto/upload/UploadCompleteResponseDto';
import { UploadProgressDto } from '../../shared/dto/upload/UploadProgressDto';
import { UploadSessionAddDto } from '../../shared/dto/upload/UploadSessionAddDto';
import { UploadSessionDto } from '../../shared/dto/upload/UploadSessionDto';
import { environment } from '../../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class UploadService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${environment.apiUrl}/Upload`;

  private readonly chunkSize = 10 * 1024 * 1024;

  private readonly maxRetries = 3;

  upload(file: File, mediaAssetId: number): Observable<UploadProgressDto> {
    return defer(() => {
      const totalChunks = Math.ceil(file.size / this.chunkSize);

      if (totalChunks === 0) {
        return throwError(() => new Error('Cannot upload an empty file.'));
      }

      const dto: UploadSessionAddDto = {
        fileName: file.name,
        fileSize: file.size,
        chunkSize: this.chunkSize,
        mediaAssetId: mediaAssetId,
        totalChunks: totalChunks,
      };

      console.log(dto);

      return this.createSession(dto).pipe(
        switchMap((session) => {
          localStorage.setItem('pendingUploadId', session.uploadId.toString());
          return this.uploadChunks(file, session);
        }),
      );
    });
  }

  resume(file: File, uploadId: number): Observable<UploadProgressDto> {
    return this.getById(uploadId).pipe(
      switchMap((session) => {
        // The API should also validate that this file
        // matches the original upload session.
        console.log(file.name)
        console.log(session.fileName)
        if (
          session.fileName !== file.name ||
          session.fileSize !== file.size ||
          session.chunkSize !== this.chunkSize
        ) {
          return throwError(
            () => new Error('The selected file does not match the upload.'),
          );
        }

        if (session.status === 'Completed') {
          return throwError(
            () => new Error('This upload has already been completed.'),
          );
        }
        if (session.status === 'Failed') {
          return throwError(
            () => new Error('This upload session cannot be resumed.'),
          );
        }

        return this.uploadChunks(file, session);
      }),
    );
  }

  private createSession(
    dto: UploadSessionAddDto,
  ): Observable<UploadSessionDto> {
    return this.http.post<UploadSessionDto>(`${this.apiUrl}/Add`, dto);
  }

  private getById(uploadId: number): Observable<UploadSessionDto> {
    return this.http.get<UploadSessionDto>(`${this.apiUrl}/GetById/${uploadId}`);
  }

  public getByMediaAssetId(mediaAssetId: number): Observable<UploadSessionDto> {
    return this.http.get<UploadSessionDto>(`${this.apiUrl}/GetByMediaAssetId/${mediaAssetId}`);
  }

  private uploadChunks(
    file: File,
    session: UploadSessionDto,
  ): Observable<UploadProgressDto> {
    return defer(() => {
      const uploaded = new Set(session.uploadedChunks);

      const missingChunks = Array.from(
        { length: session.totalChunks },
        (_, index) => index,
      ).filter((index) => !uploaded.has(index));

      const progress = (
        status: UploadProgressDto['status'],
      ): UploadProgressDto => ({
        uploadId: session.uploadId,
        uploadedChunks: uploaded.size,
        totalChunks: session.totalChunks,
        percentage: Math.round((uploaded.size / session.totalChunks) * 100),
        status,
      });

      return concat(
        of(progress('uploading')),

        from(missingChunks).pipe(
          concatMap((index) =>
            this.uploadChunk(file, session.uploadId, index).pipe(
              map(() => {
                uploaded.add(index);
                return progress('uploading');
              }),
            ),
          ),
        ),
        defer(() => of(progress('processing'))),
        this.completeUpload(session.uploadId).pipe(
          map((response) => {
            if (localStorage.getItem('pendingUploadId') === session.uploadId.toString()) {
              localStorage.removeItem('pendingUploadId');
            }
            return {
              ...progress('completed'),
              message: response.message,
              transcodingQueued: response.transcodingQueued,
            };
          }),
        ),
      );
    });
  }

  private uploadChunk(
    file: File,
    uploadId: number,
    index: number,
  ): Observable<void> {
    const start = index * this.chunkSize;
    const end = Math.min(start + this.chunkSize, file.size);

    const chunk = file.slice(start, end);

    const formData = new FormData();
    formData.append('file', chunk, `${index}.part`);

    return this.http
      .put<void>(`${this.apiUrl}/UploadChunk/${uploadId}/chunks/${index}`, formData)
      .pipe(
        retry({
          count: this.maxRetries,
          delay: (error, retryCount) => {
            // Do not retry permanent client errors.
            // Network failures have status 0.
            if (
              error.status >= 400 &&
              error.status < 500 &&
              error.status !== 408 &&
              error.status !== 429
            ) {
              return throwError(() => error);
            }

            return timer(Math.min(1000 * 2 ** (retryCount - 1), 8000));
          },
        }),
      );
  }

  private completeUpload(
    uploadId: number,
  ): Observable<UploadCompleteResponseDto> {
    return this.http.post<UploadCompleteResponseDto>(
      `${this.apiUrl}/Complete/${uploadId}`,
      {},
    );
  }
}
