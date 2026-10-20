import id from '@angular/common/locales/id';
import { Component, computed } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { EnumConverterService } from '../../../../core/services/enum-converter.service';
import { HttpService } from '../../../../core/services/http.service';
import { HighlightTypeText } from '../../../../shared/enums/HighlightType';

@Component({
  selector: 'app-movie-details',
  imports: [],
  templateUrl: './movie-details.component.html',
  styleUrl: './movie-details.component.scss'
})
export class MovieDetailsComponent {

  movieId: number | undefined;
  movie!: MovieDto;
  isLoading: boolean = true;

  ribbonText = computed(() =>
    this.enumConverter.getText(this.movie.highlight, HighlightTypeText)
  );

  releaseDate = computed(() => {
    console.log(this.movie.releaseDate)
    const date = new Date(this.movie.releaseDate);
    return (
      date.getFullYear().toString() +
      '.' +
      date.getMonth().toString() +
      '.' +
      date.getDate().toString()
    );
  });

  constructor(
    private router: Router,
    private readonly route: ActivatedRoute,
    private httpService: HttpService,
    private enumConverter: EnumConverterService,
  ) { }

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      this.movieId = Number(params.get('id'));
    });

    if (!this.movieId) {
      this.router.navigate(["/home"])
    }

    this.httpService.getMovieById(this.movieId!).subscribe({
      next: (movie) => {
        this.movie = movie;
        this.isLoading = false;
      },
    });
  }

  play() {
    this.router.navigate(["/movie/details/player", this.movie.mediaAssetId])
  }

  onGenreClick(genre: string) {
    this.router.navigate(['search'], { queryParams: { genre: genre } });
  }
}
