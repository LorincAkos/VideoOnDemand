import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { MovieAddDto } from '../../../../shared/dto/movie/MovieAddDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { formatDate, toDate } from '../../../../shared/utils/utils';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { ActivatedRoute, Router } from '@angular/router';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { NotificationService } from '../../../../core/services/notification.service';
import { GenreService } from '../../../../core/api/genre.service';
import { MovieService } from '../../../../core/api/movie.service';

@Component({
  selector: 'app-movie-editor',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
  ],
  templateUrl: './movie-editor.component.html',
  styleUrl: './movie-editor.component.scss',
})
export class MovieEditorComponent implements OnInit {
  private fb = inject(FormBuilder);
  private readonly genreService = inject(GenreService)
    private readonly movieService = inject(MovieService)
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType).filter(
    (value) => typeof value === 'number',
  );

  movieId: number | undefined = undefined;
  movie: MovieDto | undefined = undefined;
  genreList: GenreDto[] = [];

  movieForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: [''],
    releaseDate: [new Date(), Validators.required],
    highlight: [HighlightType.None, Validators.required],
    genreNames: this.fb.control<string[]>([]),
  });

  constructor(
    private readonly route: ActivatedRoute,
    private readonly router: Router,
    private readonly notificationService: NotificationService,
  ) { }
  ngOnInit(): void {
    this.genreService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    });

    this.route.queryParamMap.subscribe((params) => {
      this.movieId = Number(params.get('id'));
    });
    if (!this.movieId) {
      return;
    }

    this.movieService.getMovieById(this.movieId).subscribe({
      next: (movie) => {
        this.movie = movie;
        this.formSetter();
      },
    });
  }

  formSetter() {
    if (this.movie) {
      this.movieForm.patchValue({
        title: this.movie.title,
        description: this.movie.description,
        imageUrl: this.movie.imageUrl,
        releaseDate: toDate(this.movie.releaseDate),
        highlight: this.movie.highlight,
        genreNames: this.movie.genres,
      });
      console.log('DTO:', typeof this.movie.releaseDate);
      console.log('Form:', this.movie);
    }
  }

  submit(): void {
    if (this.movieForm.invalid) {
      this.movieForm.markAllAsTouched();
      return;
    }

    const formValue = this.movieForm.getRawValue();
    const dto = {
      ...formValue,
      releaseDate: formatDate(formValue.releaseDate!),
    } as MovieAddDto;

    console.log(dto);
    if (this.movie) {
      this.movieService.updateMovie(this.movieId!, dto).subscribe({
        next: () => {
          this.notificationService.show(
            'Movie updated successfully.',
            'success',
          );
          this.router.navigate(['/dashboard/movie-list'])
        },
        error: (err) => {
          console.error('Failed to update movie:', err);
          this.notificationService.show('Failed to update movie.', 'error');
        },
      });
      return;
    }

    this.movieService.addMovie(dto).subscribe({
      next: () => {
        this.notificationService.show('Movie added successfully.', 'success');
        this.router.navigate(['/dashboard/movie-list'])
      },
      error: () => {
        this.notificationService.show('Failed to update movie.', 'error');
      },
    });
  }

  back() {
    this.router.navigate(["/dashboard/movie-list"]);
  }
}
