import { Component, computed, OnInit, signal } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { MatIcon } from '@angular/material/icon';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import {
  HighlightType,
  HighlightTypeText,
} from '../../../../shared/enums/HighlightType';
import { ActivatedRoute, Router } from '@angular/router';
import { HttpService } from '../../../../core/services/http.service';
import { EnumConverterService } from '../../../../core/services/enum-converter.service';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelect, MatOption } from '@angular/material/select';
import { SeasonDto } from '../../../../shared/dto/season/SeasonDto';

import { SingleSelectComponent } from '../../../../shared/components/single-select/single-select.component';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-series-details',
  imports: [MatTabsModule, MatIcon, MatFormFieldModule, SingleSelectComponent, DatePipe],
  templateUrl: './series-details.component.html',
  styleUrl: './series-details.component.scss',
})
export class SeriesDetailsComponent implements OnInit {
   readonly series = signal<SeriesDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);

  readonly selectedSeasonIndex = signal(0);

  readonly fallbackImage = '/assets/images/media-placeholder.jpg';

  readonly seasons = computed(() =>
    [...(this.series()?.seasons ?? [])].sort(
      (a, b) => a.seasonNumber - b.seasonNumber
    )
  );

  readonly selectedSeason = computed(() =>
    this.seasons()[this.selectedSeasonIndex()] ?? null
  );

  readonly episodes = computed(() =>
    [...(this.selectedSeason()?.episodes ?? [])].sort(
      (a, b) => a.episodeNumber - b.episodeNumber
    )
  );

  readonly totalEpisodes = computed(() => {
    let x = 0;
    this.series()?.seasons.map(s => s.episodes.length).forEach(s => x += s)
    return x
  })

  readonly firstPlayableEpisode = computed(() => {
    for (const season of this.seasons()) {
      const episode = [...season.episodes].sort(
        (a, b) => a.episodeNumber - b.episodeNumber
      ).find(e => e);

      if (episode) {
        return episode;
      }
    }

    return null;
  });

  constructor(
    private router: Router,
    private readonly route: ActivatedRoute,
    private httpService: HttpService,
    private enumConverter: EnumConverterService,
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));

    if (!Number.isInteger(id) || id <= 0) {
      this.error.set(true);
      this.loading.set(false);
      return;
    }

    this.httpService.getSeriesById(id).subscribe({
      next: series => {
        this.series.set(series);
        this.selectedSeasonIndex.set(0);
        this.loading.set(false);
      },
      error: () => {
        this.error.set(true);
        this.loading.set(false);
      },
    });
  }

  selectSeason(index: number): void {
    this.selectedSeasonIndex.set(index);
  }

  play(id: number) {
    this.router.navigate(['series/details/player', id]);
  }

  playFirstEpisode(): void {
    const episode = this.firstPlayableEpisode();

    if (episode) {
      this.play(episode.id);
    }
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
}
