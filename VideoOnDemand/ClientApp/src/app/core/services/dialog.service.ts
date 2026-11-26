import { inject, Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { map, Observable } from 'rxjs';
import { MediaUploadDialogComponent } from '../../features/dashboard/components/media-upload-dialog/media-upload-dialog.component';
import { DeleteDialogComponent } from '../../features/dashboard/components/delete-dialog/delete-dialog.component';
import { GenreDialogComponent } from '../../features/dashboard/components/genre-dialog/genre-dialog.component';

@Injectable({
  providedIn: 'root',
})
export class DialogService {
  private readonly dialog = inject(MatDialog)

  openMediaUpload(id: number): Observable<boolean | undefined> {
    return this.dialog
      .open<
        MediaUploadDialogComponent,
        { id: number },
        boolean
      >(MediaUploadDialogComponent, {
        width: '500px',
        data: { id },
        panelClass: 'media-upload-dialog',
        disableClose: true
      })
      .afterClosed();
  }

  openGenreEditor(id: number | undefined): Observable<boolean | undefined> {
    return this.dialog
      .open<
        GenreDialogComponent,
        { id: number | undefined },
        boolean
      >(GenreDialogComponent, {
        width: '500px',
        data: { id },
        panelClass: 'genre-editor-dialog',
        disableClose: false
      })
      .afterClosed();
  }

  openDeleteConfirmation(): Observable<boolean> {
    return this.dialog
      .open<DeleteDialogComponent, boolean>(DeleteDialogComponent, {
        width: '400px',
        height: '320px',
        panelClass: 'delete-confirmation-dialog',
        disableClose: false,
      })
      .afterClosed()
      .pipe(map((result) => result ?? false));
  }
}
