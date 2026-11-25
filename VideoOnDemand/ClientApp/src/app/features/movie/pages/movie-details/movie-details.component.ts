import { Component, computed, inject, signal } from '@angular/core';
import { Router, ActivatedRoute, RouterLink } from '@angular/router';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../../core/services/auth.service';
import { WatchHistoryService } from '../../../../core/api/watch-history.service';
import { WatchState } from '../../../../shared/enums/WatchState';
import { finalize } from 'rxjs';
import { MovieService } from '../../../../core/api/movie.service';

@Component({
  selector: 'app-movie-details',
  imports: [DatePipe, RouterLink],
  templateUrl: './movie-details.component.html',
  styleUrl: './movie-details.component.scss'
})
export class MovieDetailsComponent {
  private readonly movieService = inject(MovieService)
  readonly movie = signal<MovieDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';
  watchState: WatchState | null = null;
  savingWatchState = false;
  readonly highlightType = HighlightType
  readonly WatchState = WatchState;

  ribbonText = computed(() =>
    this.movie() !== null ? this.highlightType[this.movie()!.highlight] : this.highlightType.None
  );

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    readonly authService: AuthService,
    private readonly watchHistoryService: WatchHistoryService,

  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.error.set(true);
      this.loading.set(false);
      return;
    }

    this.movieService.getMovieById(id).subscribe({
      next: (movie) => {
        this.movie.set(movie);
        this.loading.set(false);
        this.loadWatchState(movie.id);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  play() {
    const selectedMovie = this.movie();

    if (!selectedMovie) return;

    this.router.navigate(["/movie/details/player", selectedMovie.mediaAssetId]);
  }

  back() {
    this.router.navigate(["/movie"]);
  }

  onGenreClick(genre: string) {
    this.router.navigate(['search'], { queryParams: { genre: genre } });
  }

  formatDuration(seconds: number | undefined): string {
    if(seconds == undefined) return 'Unknown'    
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);

    return hours > 0
      ? `${hours}h ${minutes}m`
      : minutes > 0 ? `${minutes}m` : 'Less than a minute';
  }
  onImageError(event: Event): void {
    const image = event.target as HTMLImageElement;

    if (!image.src.endsWith(this.fallbackImage)) {
      image.src = this.fallbackImage;
    }
  }
  login() {
    this.router.navigate(["/login"], { queryParams: { returnUrl: this.router.url } });
  }

  loadWatchState(movieId: number): void {
    if (!this.authService.isLoggedIn()) return;

    this.watchHistoryService.getMovieState(movieId).subscribe({
      next: result => {
        this.watchState = result.state;
        console.log(result.state)
      },
      error: error => {
        console.error('Could not load watch state:', error);
      },
    });
  }

  planToWatch(movieId: number): void {
    if (this.savingWatchState) return;

    this.savingWatchState = true;

    this.watchHistoryService
      .setMovieState(movieId, WatchState.PlanToWatch)
      .pipe(finalize(() => this.savingWatchState = false))
      .subscribe({
        next: () => {
          this.watchState = WatchState.PlanToWatch;
        },
        error: error => {
          console.error('Could not update watch state:', error);
        },
      });
  }
  test(){
    console.log("ads")
  }
}