import { Component, inject, OnInit } from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogModule,
  MatDialogRef,
} from '@angular/material/dialog';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { FormBuilder, ReactiveFormsModule } from '@angular/forms';
import { GenreEditDto } from '../../../../shared/dto/genre/GenreEditDto';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatInputModule } from '@angular/material/input';
import { GenreService } from '../../../../core/api/genre.service';

@Component({
  selector: 'app-genre-dialog',
  imports: [
    MatDialogModule,
    MatFormFieldModule,
    MatInputModule,
    ReactiveFormsModule,
  ],
  templateUrl: './genre-dialog.component.html',
  styleUrl: './genre-dialog.component.scss',
})
export class GenreDialogComponent implements OnInit {
  private fb = inject(FormBuilder);
  private readonly genreService = inject(GenreService);
  readonly data = inject<{ id: number | undefined }>(MAT_DIALOG_DATA);
  originalGenre: GenreDto | undefined;

  genreName = this.fb.nonNullable.control<string>('');
  readonly genreForm = this.fb.group({
    name: this.genreName,
  });
  
  constructor(
    private readonly dialogRef: MatDialogRef<GenreDialogComponent, boolean>,
  ) {}

  ngOnInit(): void {
    const id = this.data.id;
    if (id) {
      this.genreService.getGenreById(id).subscribe({
        next: (genre) => {
          this.originalGenre = genre;
          this.genreName.setValue(genre.name);
        },
      });
    }
  }

  formSetter() {}
  isGenremodified(): boolean {
    return this.originalGenre?.name !== this.genreName.value;
  }

  submit(): void {
    const formValue = this.genreName.getRawValue();
    const dto: GenreEditDto = { name: formValue };

    if (!this.originalGenre) {
      console.log(dto);
      this.genreService.addGenre(dto).subscribe({
        next: () => {
          console.log('Added');
          this.dialogRef.close(true);
        },
        error: (err) => {
          console.log(err);
          this.dialogRef.close(false);
        },
      });
      return;
    }
    if (this.isGenremodified())
      this.genreService.updateGenre(this.originalGenre.id, dto).subscribe({
        next: () => {
          this.dialogRef.close(true);
        },
        error: () => {
          this.dialogRef.close(false);
        },
      });
  }

  close(): void {
    this.dialogRef.close();
  }
}
