import { Component, inject } from '@angular/core';
import {
  MatDialogRef,
  MAT_DIALOG_DATA,
  MatDialogModule,
} from '@angular/material/dialog';
import { UploadService } from '../../../../core/services/upload.service';
import { MatProgressBarModule } from '@angular/material/progress-bar';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-media-upload-dialog',
  imports: [MatDialogModule, MatProgressBarModule],
  templateUrl: './media-upload-dialog.component.html',
  styleUrl: './media-upload-dialog.component.scss',
})
export class MediaUploadDialogComponent {
  readonly data = inject<{ id: number }>(MAT_DIALOG_DATA);
  mediaAssetId = this.data.id;

  selectedFile: File | null = null;
  errorMessage: string | null = null;
  uploadProgress = 0;
  uploadStatus: 'uploading' | 'processing' | 'completed' = 'uploading';
  progressBarMode: 'determinate' | 'query' = 'determinate';
  uploadId: string | null = null;
  isUploading = false;

  constructor(
    private readonly uploadService: UploadService,
    private readonly dialogRef: MatDialogRef<
      MediaUploadDialogComponent,
      boolean
    >,
    private readonly notificationService: NotificationService,
  ) { }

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

  resumeUpload(file: File): void {
    if (!this.uploadId) {
      return;
    }

    this.uploadService.resume(file, this.uploadId).subscribe({
      next: (progress) => {
        this.uploadProgress = progress.percentage;
        this.uploadStatus = progress.status;
      },
      error: (error) => {
        console.error(error);
      },
    });
  }

  onCloseClick(): void {
    if (this.isUploading) {
      return;
    }

    this.dialogRef.close();
  }
}
