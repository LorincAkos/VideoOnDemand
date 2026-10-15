import { Injectable } from '@angular/core';
import { MatDialog } from '@angular/material/dialog';
import { Observable } from 'rxjs';
import { MediaUploadDialogComponent } from '../../features/dashboard/components/media-upload-dialog/media-upload-dialog.component';

@Injectable({
  providedIn: 'root',
})
export class DialogService {
  constructor(private readonly dialog: MatDialog) {}

  openMediaUpload(id: number): Observable<boolean | undefined> {
    return this.dialog
      .open<
        MediaUploadDialogComponent,
        { id: number },
        boolean
      >(MediaUploadDialogComponent, { width: '500px', data: { id }, disableClose: true })
      .afterClosed();
  }
}
