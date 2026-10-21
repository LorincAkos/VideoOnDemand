import { Component, computed, OnInit, signal } from '@angular/core';
import { MovieCardComponent } from "../../components/movie-card/movie-card.component";
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { HttpService } from '../../../../core/services/http.service';
import { MovieSearchDto } from '../../../../shared/dto/movie/MovieSearchDto';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-movie-summary',
  imports: [MovieCardComponent,
    FormsModule,
    MatPaginatorModule,],
  templateUrl: './movie-summary.component.html',
  styleUrl: './movie-summary.component.scss'
})
export class MovieSummaryComponent implements OnInit {

  movies = signal<Array<MovieDto>>([]);
  movieSearch: MovieSearchDto = new MovieSearchDto(); readonly loading = signal(true);
  readonly error = signal(false);

  readonly searchTerm = signal('');
  readonly selectedGenre = signal('');

  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);

  readonly genres = computed(() => {
    const names = this.movies()
      .flatMap(movie => movie.genres.map(genre => genre));

    return [...new Set(names)].sort();
  });

  readonly filteredMovies = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const genre = this.selectedGenre();

    return this.movies().filter(movie => {
      const matchesSearch =
        movie.title.toLowerCase().includes(search);

      const matchesGenre =
        !genre || movie.genres.some(g => g === genre);

      return matchesSearch && matchesGenre;
    });
  });

  readonly pagedMovies = computed(() => {
    const start = this.pageIndex() * this.pageSize();
    return this.filteredMovies().slice(start, start + this.pageSize());
  });

  constructor(private readonly httpService: HttpService) { }

  ngOnInit(): void {
    this.httpService.getMovieRange(this.movieSearch).subscribe({
      next: (movies) => {
        this.movies.set(movies);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    })
  }
  updateSearch(value: string): void {
    this.searchTerm.set(value);
    this.pageIndex.set(0);
  }

  updateGenre(value: string): void {
    this.selectedGenre.set(value);
    this.pageIndex.set(0);
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
  }

}
