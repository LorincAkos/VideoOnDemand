import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpService } from '../../../../core/services/http.service';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { MovieCardComponent } from '../../../movie/components/movie-card/movie-card.component';
import { SeriesCardComponent } from '../../components/series-card/series-card.component';
import { SeriesSearchDto } from '../../../../shared/dto/series/SeriesSearchDto';

@Component({
  selector: 'app-series-summary',
  imports: [SeriesCardComponent],
  templateUrl: './series-summary.component.html',
  styleUrl: './series-summary.component.scss',
})
export class SeriesSummaryComponent implements OnInit {
  series: SeriesDto[] = [];
  seriesSearch: SeriesSearchDto = new SeriesSearchDto();
  isLoading: boolean = true;

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly httpService: HttpService,
  ) {}
  ngOnInit(): void {
    this.httpService.getSeriesRange(this.seriesSearch).subscribe({
      next: (series) => {
        this.series = series;
        this.isLoading = false;
      },
    });
  }

  test(id: number) {
    this.router.navigate(['/series/details'], {
      queryParams: { ...this.route.snapshot.queryParams, id: id },
    });
  }
}
