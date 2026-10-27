import id from '@angular/common/locales/id';
import { Component, computed, signal } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { EnumConverterService } from '../../../../core/services/enum-converter.service';
import { HttpService } from '../../../../core/services/http.service';
import { HighlightType, HighlightTypeText } from '../../../../shared/enums/HighlightType';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../../core/services/auth.service';

@Component({
  selector: 'app-movie-details',
  imports: [DatePipe],
  templateUrl: './movie-details.component.html',
  styleUrl: './movie-details.component.scss'
})
export class MovieDetailsComponent {


  readonly movie = signal<MovieDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';
  highlightType = HighlightType

  ribbonText = computed(() =>
    this.movie() !== null ? this.highlightType[this.movie()!.highlight] : this.highlightType.None
  );

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly httpService: HttpService,
    readonly authService: AuthService,

  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.error.set(true);
      this.loading.set(false);
      return;
    }

    this.httpService.getMovieById(id).subscribe({
      next: (movie) => {
        this.movie.set(movie);
        this.loading.set(false);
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

  formatDuration(seconds: number): string {
    const hours = Math.floor(seconds / 3600);
    const minutes = Math.floor((seconds % 3600) / 60);

    return hours > 0
      ? `${hours}h ${minutes}m`
      : `${minutes}m`;
  }
  onImageError(event: Event): void {
  const image = event.target as HTMLImageElement;

  if (!image.src.endsWith(this.fallbackImage)) {
    image.src = this.fallbackImage;
  }
}
login(){
  this.router.navigate(["/movie"], {queryParams:{returnUrl:this.router.url} });
}
}