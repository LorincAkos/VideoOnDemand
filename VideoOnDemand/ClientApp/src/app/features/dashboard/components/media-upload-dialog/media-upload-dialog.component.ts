import { Component, inject } from '@angular/core';
import { MatDialogRef, MAT_DIALOG_DATA, MatDialogModule } from '@angular/material/dialog';

@Component({
  selector: 'app-media-upload-dialog',
  imports: [MatDialogModule],
  templateUrl: './media-upload-dialog.component.html',
  styleUrl: './media-upload-dialog.component.scss',
})
export class MediaUploadDialogComponent {
  private readonly dialogRef =
    inject<MatDialogRef<MediaUploadDialogComponent, boolean>>(MatDialogRef);

  readonly movieId = inject<number>(MAT_DIALOG_DATA);

  selectedFile: File | null = null;
  uploading = false;
  errorMessage: string | null = null;

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.selectedFile = input.files?.[0] ?? null;
    this.errorMessage = null;
  }

  upload(): void {
    if (!this.selectedFile || this.uploading) {
      return;
    }

    this.uploading = true;
    this.errorMessage = null;

    // this.mediaService.uploadMovie(
    //   this.movieId,
    //   this.selectedFile
    // ).subscribe({
    //   next: () => {
    //     this.dialogRef.close(true);
    //   },
    //   error: (error) => {
    //     console.error(error);
    //     this.errorMessage = 'Failed to upload the video.';
    //     this.uploading = false;
    //   }
    // });
  }

  onCloseClick(): void {
    if (this.uploading) {
      return;
    }

    this.dialogRef.close();
  }
}
