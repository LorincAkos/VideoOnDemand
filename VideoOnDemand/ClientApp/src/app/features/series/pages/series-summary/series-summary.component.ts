import { Component, computed, OnInit, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpService } from '../../../../core/services/http.service';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { MovieCardComponent } from '../../../movie/components/movie-card/movie-card.component';
import { SeriesCardComponent } from '../../components/series-card/series-card.component';
import { SeriesSearchDto } from '../../../../shared/dto/series/SeriesSearchDto';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-series-summary',
  imports: [SeriesCardComponent,
    FormsModule,
    MatPaginatorModule,],
  templateUrl: './series-summary.component.html',
  styleUrl: './series-summary.component.scss',
})
export class SeriesSummaryComponent implements OnInit {

  seriesSearch: SeriesSearchDto = new SeriesSearchDto();
  series = signal<Array<SeriesDto>>([]);
  readonly loading = signal(true);
  readonly error = signal(false);

  readonly searchTerm = signal('');
  readonly selectedGenre = signal('');

  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);

  readonly genres = computed(() => {
    const names = this.series()
      .flatMap(movie => movie.genres.map(genre => genre));

    return [...new Set(names)].sort();
  });

  readonly filteredSeries = computed(() => {
    const search = this.searchTerm().trim().toLowerCase();
    const genre = this.selectedGenre();

    return this.series().filter(s => {
      const matchesSearch =
        s.title.toLowerCase().includes(search);

      const matchesGenre =
        !genre || s.genres.some(g => g === genre);

      return matchesSearch && matchesGenre;
    });
  });

  readonly pagedSeries = computed(() => {
    const start = this.pageIndex() * this.pageSize();
    return this.filteredSeries().slice(start, start + this.pageSize());
  });

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly httpService: HttpService,
  ) { }
  ngOnInit(): void {
    this.httpService.getSeriesRange(this.seriesSearch).subscribe({
      next: (series) => {
        this.series.set(series)
        this.loading.set(false)
      },
    });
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
