import { Component, computed, OnInit, signal } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { MatIcon } from '@angular/material/icon';
import { SeriesDto } from '../../../../shared/dto/SeriesDto';
import {
  HighlightType,
  HighlightTypeText,
} from '../../../../shared/enums/HighlightType';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpService } from '../../../../core/services/http.service';
import { EnumConverterService } from '../../../../core/services/enum-converter.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelect, MatOption } from '@angular/material/select';
import { SeasonDto } from '../../../../shared/dto/SeasonDto';

import { SingleSelectComponent } from '../../../../shared/components/single-select/single-select.component';

@Component({
  selector: 'app-series-details',
  imports: [MatTabsModule, MatIcon, MatFormFieldModule, SingleSelectComponent],
  templateUrl: './series-details.component.html',
  styleUrl: './series-details.component.scss',
})
export class SeriesDetailsComponent implements OnInit {
  seriesId!: number;
  series!: SeriesDto;
  isLoading: boolean = true;
  selectedSeason = signal<SeasonDto | null>(null);
  filteredSeasons: Pick<SeasonDto, 'id' | 'title' | 'seasonNumber'>[] = [];

  ribbonText = computed(() =>
    this.enumConverter.getText(this.series.highLightType, HighlightTypeText),
  );

  releaseDate = computed(() => {
    const date = new Date(this.series.release);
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
  ) {}

  ngOnInit(): void {
    this.route.queryParamMap.subscribe((params) => {
      this.seriesId = Number(params.get('id'));
    });

    console.log(this.seriesId)

    this.httpService.getSeriesById(1).subscribe({
      next: (series) => {
        this.series = series;
        this.filteredSeasons = series.seasons.map(
          ({ id, title, seasonNumber }) => ({ id, title, seasonNumber }),
        );
        this.series.seasons[1].episodes[0].title = 'asdasdasdasdasd';
        // this.selectedSeason.set(series.seasons[1])
        this.isLoading = false;
      },
    });
    console.log(this.seriesId);
  }

  onPlayClick(id: number) {
    this.router.navigate(['series/details/player', id]);
  }

  onSeasonSelect(id: number) {
    this.selectedSeason.set(
      this.series.seasons.find((s) => s.id == id) ?? null,
    );
  }

  onGenreClick(genre: string) {
    this.router.navigate(['search'], { queryParams: { genre: genre } });
  }
}
