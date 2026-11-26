import { Component, DestroyRef, inject } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CustomVideoPlayerComponent } from '../../../../shared/components/custom-video-player/custom-video-player.component';
import { MovieService } from '../../../../core/api/movie.service';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { map, distinctUntilChanged, tap, switchMap } from 'rxjs';

@Component({
  selector: 'app-movie-player',
  imports: [CustomVideoPlayerComponent],
  templateUrl: './movie-player.component.html',
  styleUrl: './movie-player.component.scss'
})
export class MoviePlayerComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly destroyRef = inject(DestroyRef);
  private readonly movieService = inject(MovieService);
  private readonly router = inject(Router);

  mediaId: number | null = null;
  movie: MovieDto | null = null;

  loading = true;
  errorMessage: string | null = null;

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map(params => Number(params.get('id'))),
        distinctUntilChanged(),
        tap(() => {
          this.loading = true;
          this.errorMessage = null;
          this.movie = null;
        }),
        switchMap(mediaId => {
          if (!Number.isInteger(mediaId) || mediaId <= 0) {
            throw new Error('Invalid movie ID.');
          }

          this.mediaId = mediaId;

          return this.movieService.getMovieByMediaAssetId(mediaId);
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: (movie) => {
          this.movie = movie

          this.loading = false;
        },
        error: () => {
          this.loading = false;
          this.errorMessage = 'The movie could not be loaded.';
        },
      });
  }

  back() {
    console.log(this.movie)
    if (this.movie) {
      this.router.navigate(["movie/details/" + this.movie.id]);
      return;
    }
    this.router.navigate(["/movie"]);
  }
}
