import { Component, inject, OnInit, signal } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { FormsModule } from '@angular/forms';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { CatalogDto } from '../../../../shared/dto/catalog/CatalogDto';
import { ItemCardComponent } from '../../../../shared/components/item-card/item-card.component';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatOption, MatSelect, MatSelectChange } from '@angular/material/select';
import { GenreService } from '../../../../core/api/genre.service';
import { MovieService } from '../../../../core/api/movie.service';

@Component({
  selector: 'app-movie-summary',
  imports: [
    FormsModule,
    MatPaginatorModule, ItemCardComponent,
    MatFormField,
    MatLabel,
    MatOption,
    MatSelect
  ],
  templateUrl: './movie-summary.component.html',
  styleUrl: './movie-summary.component.scss'
})
export class MovieSummaryComponent implements OnInit {
  private readonly genreService = inject(GenreService)
  private readonly movieService = inject(MovieService)
  movies = signal<Array<CatalogDto>>([]);
  totalCount = signal<number>(0);
  readonly loading = signal(true);
  readonly error = signal(false);

  readonly searchTerm = signal('');

  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);

  genres: GenreDto[] = [];
  selectedGenreIds: number[] = [];

  ngOnInit(): void {
    this.genreService.getGenreRange().subscribe({
      next: (genres) => {
        this.genres = genres;
      },
    });

    this.loadItems()
  }

  loadItems() {
    this.movieService.getMovieRange(
      {
        title: this.searchTerm(),
        genreIds: this.selectedGenreIds,
        pageIndex: this.pageIndex(),
        pageSize: this.pageSize()
      }).subscribe({
        next: (result) => {
          this.movies.set(result.items);
          this.totalCount.set(result.totalCount)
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

  onGenreChange(event: MatSelectChange): void {
    this.selectedGenreIds = event.value
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex.set(event.pageIndex);
    this.pageSize.set(event.pageSize);
    this.loadItems()
  }

  search() {
    this.loadItems()
  }
}
