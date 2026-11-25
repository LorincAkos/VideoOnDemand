import { Component, inject, OnInit } from '@angular/core';
import {
  MatDialogRef,
  MAT_DIALOG_DATA,
  MatDialogModule,
} from '@angular/material/dialog';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { NotificationService } from '../../../../core/services/notification.service';
import { UploadService } from '../../../../core/api/upload.service';
import { UploadSessionDto } from '../../../../shared/dto/upload/UploadSessionDto';

@Component({
  selector: 'app-media-upload-dialog',
  imports: [MatDialogModule, MatProgressBarModule],
  templateUrl: './media-upload-dialog.component.html',
  styleUrl: './media-upload-dialog.component.scss',
})
export class MediaUploadDialogComponent implements OnInit {
  readonly data = inject<{ id: number }>(MAT_DIALOG_DATA);
  mediaAssetId = this.data.id;

  selectedFile: File | null = null;
  errorMessage: string | null = null;
  uploadProgress = 0;
  uploadStatus: 'uploading' | 'processing' | 'completed' = 'uploading';
  progressBarMode: 'determinate' | 'query' = 'determinate';
  uploadSession: UploadSessionDto | null = null;
  uploadId: number | null = null;
  isUploading = false;

  constructor(
    private readonly uploadService: UploadService,
    private readonly dialogRef: MatDialogRef<
      MediaUploadDialogComponent,
      boolean
    >,
    private readonly notificationService: NotificationService,
  ) { }

  ngOnInit(): void {
    this.checkAvailableSession()
  }

  checkAvailableSession() {
    this.uploadService.getByMediaAssetId(this.mediaAssetId).subscribe({
      next: (uploadSession) => {
        this.uploadSession = uploadSession
      },
    })
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.selectedFile = input.files?.[0] ?? null;
    this.errorMessage = null;
  }

  upload(): void {
    if (!this.selectedFile || this.isUploading) {
      return;
    }
    this.errorMessage = null;
    this.isUploading = true;

    console.log(this.mediaAssetId);
    this.uploadService.upload(this.selectedFile, this.mediaAssetId).subscribe({
      next: (progress) => {
        this.uploadProgress = progress.percentage;
        this.uploadId = progress.uploadId;

        if (progress.status === 'processing') {
          this.progressBarMode = 'query';
        }

        if (progress.status === 'completed') {
          this.isUploading = false;
          if (progress.transcodingQueued === false) {
            this.notificationService.show(
              progress.message ??
              'Upload succeeded, but transcoding could not be queued.',
              'warning',
            );
          } else {
            this.notificationService.show(
              'File uploaded successfully.',
              'success',
            );
          }
          this.dialogRef.close(true);
        }
      },
      error: (error) => {
        this.isUploading = false;
        console.error('Upload failed:', error);
        this.notificationService.show('File upload failed.', 'error');
      },
    });
  }

  resumeUpload(): void {
    if (!this.selectedFile || !this.uploadSession || this.isUploading) {
      return;
    }
    this.errorMessage = null;
    this.isUploading = true;

    this.uploadService.resume(this.selectedFile, this.uploadSession.uploadId).subscribe({
      next: (progress) => {
        this.uploadProgress = progress.percentage;
        this.uploadId = progress.uploadId;

        if (progress.status === 'processing') {
          this.progressBarMode = 'query';
        }

        if (progress.status === 'completed') {
          this.isUploading = false;
          if (progress.transcodingQueued === false) {
            this.notificationService.show(
              progress.message ??
              'Upload succeeded, but transcoding could not be queued.',
              'warning',
            );
          } else {
            this.notificationService.show(
              'File uploaded successfully.',
              'success',
            );
          }
          this.dialogRef.close(true);
        }
      },
      error: (error) => {
        this.isUploading = false;
        this.errorMessage = error
        console.error('Upload failed:', error);
        this.notificationService.show('File upload failed.', 'error');
      },
    });
  }

  onCloseClick(): void {
    if (this.isUploading) {
      return;
    }

    this.dialogRef.close();
  }

  deleteUploadedFileSegments(id: number) {
    this.uploadService.deleteUploadSession(id).subscribe({
      next: () => {
        this.uploadSession = null;
        this.checkAvailableSession();
        this.notificationService.show(
          'File deleted successfully.',
          'success',
        );

      },
      error: () => {
        this.notificationService.show(
              'An error occurred during the delete.',
              'error',
            );
      }
    })

  }
}
