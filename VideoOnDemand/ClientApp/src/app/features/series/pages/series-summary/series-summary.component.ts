import { Component, inject, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { FormsModule } from '@angular/forms';
import { SeriesService } from '../../../../core/api/series.service';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatSelect, MatOption, MatSelectChange } from '@angular/material/select';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { CatalogDto } from '../../../../shared/dto/catalog/CatalogDto';
import { GenreService } from '../../../../core/api/genre.service';
import { ItemCardComponent } from '../../../../shared/components/item-card/item-card.component';

@Component({
  selector: 'app-series-summary',
  imports: [
    FormsModule,
    MatPaginatorModule, MatFormField, MatLabel, MatSelect, MatOption, ItemCardComponent],
  templateUrl: './series-summary.component.html',
  styleUrl: './series-summary.component.scss',
})
export class SeriesSummaryComponent implements OnInit {
  private readonly seriesService = inject(SeriesService)
  private readonly genreService = inject(GenreService)

  series = signal<Array<CatalogDto>>([]);
  totalCount = signal<number>(0);
  readonly loading = signal(true);
  readonly error = signal(false);

  readonly searchTerm = signal('');
  readonly selectedGenre = signal('');

  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);

  genres: GenreDto[] = [];
  selectedGenreIds: number[] = [];

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
  ) { }
  ngOnInit(): void {
    this.genreService.getGenreRange().subscribe({
      next: (genres) => {
        this.genres = genres;
      },
    });
    this.loadItems()
  }

  loadItems() {
    this.seriesService.getSeriesRange(
      {
        title: this.searchTerm(),
        genreIds: this.selectedGenreIds,
        pageIndex: this.pageIndex(),
        pageSize: this.pageSize()
      }).subscribe({
        next: (result) => {
          this.series.set(result.items);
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

  search(){
    this.loadItems()
  }
}
