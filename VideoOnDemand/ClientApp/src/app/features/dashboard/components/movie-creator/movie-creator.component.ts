import { Component, inject, OnInit } from '@angular/core';
import { FormArray, FormBuilder, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { HttpService } from '../../../../core/services/http.service';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { MovieAddDto } from '../../../../shared/dto/MovieAddDto';
import { GenreDto } from '../../../../shared/dto/GenreDto';
import { formatDate } from '../../../../shared/utils/utils';

@Component({
  selector: 'app-movie-creator',
  imports: [ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule],
  templateUrl: './movie-creator.component.html',
  styleUrl: './movie-creator.component.scss'
})
export class MovieCreatorComponent implements OnInit {
  private fb = inject(FormBuilder);
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType)
    .filter(value => typeof value === 'number');

  genreList: GenreDto[] = []

  movieForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['', Validators.required],
    releaseDate: [new Date(), Validators.required],
    highLight: [HighlightType.None, Validators.required],
    genreNames: this.fb.control<string[]>([]),
    durationInSeconds: [0, [
      Validators.required,
      Validators.min(1)
    ]]
  });

  constructor(
    private readonly httpService: HttpService) {
  }
  ngOnInit(): void {
    this.httpService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    })
  }

  submit(): void {
    if (this.movieForm.invalid) {
      this.movieForm.markAllAsTouched();
      return;
    }

    const formValue = this.movieForm.getRawValue();
    const dto = { ...formValue, releaseDate: formatDate(formValue.releaseDate!) } as MovieAddDto;

    console.log(dto);
    this.httpService.addMovie(dto);
  }
}
