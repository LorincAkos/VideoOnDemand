import { Component, inject } from '@angular/core';
import { MatDialogModule, MatDialogRef } from '@angular/material/dialog';

@Component({
  selector: 'app-delete-dialog',
  imports: [MatDialogModule],
  templateUrl: './delete-dialog.component.html',
  styleUrl: './delete-dialog.component.scss'
})
export class DeleteDialogComponent {
  private readonly dialogRef =
    inject<MatDialogRef<DeleteDialogComponent, boolean>>(MatDialogRef);

  onDeleteClick(): void {
    this.dialogRef.close(true)
  }

  onCloseClick(): void {
    this.dialogRef.close(false);
  }
}
