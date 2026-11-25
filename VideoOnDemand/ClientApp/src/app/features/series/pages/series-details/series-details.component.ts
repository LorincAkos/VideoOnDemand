import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { MatTabsModule } from '@angular/material/tabs';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { MatFormFieldModule } from '@angular/material/form-field';
import { DatePipe } from '@angular/common';
import { AuthService } from '../../../../core/services/auth.service';
import { SeriesWatchStateDto } from '../../../../shared/dto/watchHistory/SeriesWatchStateDto';
import { WatchState } from '../../../../shared/enums/WatchState';
import { WatchHistoryService } from '../../../../core/api/watch-history.service';
import { finalize } from 'rxjs';
import { MediaAssetStatus } from '../../../../shared/enums/MediaAssetStatus';
import { SeriesService } from '../../../../core/api/series.service';

@Component({
  selector: 'app-series-details',
  imports: [MatTabsModule, MatFormFieldModule, DatePipe, RouterLink],
  templateUrl: './series-details.component.html',
  styleUrl: './series-details.component.scss',
})
export class SeriesDetailsComponent implements OnInit {
  private readonly seriesService = inject(SeriesService)
  readonly series = signal<SeriesDto | null>(null);
  readonly loading = signal(true);
  readonly error = signal(false);
  readonly selectedSeasonIndex = signal(0);
  readonly fallbackImage = '/assets/images/media-placeholder.jpg';
  WatchState = WatchState;
  mediaAssetStatus = MediaAssetStatus;
  savingWatchState = false;

  seriesWatchState: SeriesWatchStateDto | null = null;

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
    return x;
  })

  readonly firstPlayableEpisode = computed(() => {
    for (const season of this.seasons()) {
      const episode = [...season.episodes].sort(
        (a, b) => a.episodeNumber - b.episodeNumber
      ).find(e => e.mediaAssetStatus === this.mediaAssetStatus.Ready);

      if (episode) {
        return episode;
      }
    }

    return null;
  });

  constructor(
    readonly router: Router,
    private readonly route: ActivatedRoute,
    readonly authService: AuthService,
    private readonly watchHistoryService: WatchHistoryService,
  ) { }

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('seriesId'));

    if (!Number.isInteger(id) || id <= 0) {
      this.error.set(true);
      this.loading.set(false);
      return;
    }

    this.seriesService.getSeriesById(id).subscribe({
      next: series => {
        this.series.set(series);
        this.loading.set(false);
        this.loadSeriesWatchState(series.id);
        this.selectedSeasonIndex.set(0);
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
    this.router.navigate(['series/' + this.series()?.id + '/player', id]);
  }

  playFirstEpisode(): void {
    const episode = this.firstPlayableEpisode();

    if (episode) {
      this.play(episode.id);
    }
  }

  formatDuration(seconds: number|undefined): string {
    if(seconds === undefined) return 'Unknown'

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

  loadSeriesWatchState(seriesId: number): void {
    if (!this.authService.isLoggedIn()) return;

    this.watchHistoryService.getSeriesState(seriesId).subscribe({
      next: result => {
        this.seriesWatchState = result;
      },
      error: error => {
        console.error('Could not load series watch state:', error);
      },
    });
  }

  getContinueEpisodeId(): number | null {
    const selectedSeries = this.series();

    if (!selectedSeries) return null;

    const episodes = [...selectedSeries.seasons]
      .sort((a, b) => a.seasonNumber - b.seasonNumber)
      .flatMap(season =>
        [...season.episodes].sort(
          (a, b) => a.episodeNumber - b.episodeNumber,
        ),
      );

    const history = this.seriesWatchState;

    if (!history) return null;

    if (history.lastWatchedEpisodeId === null) {
      return episodes[0]?.id ?? null;
    }

    const lastIndex = episodes.findIndex(
      episode => episode.id === history.lastWatchedEpisodeId,
    );

    if (lastIndex < 0) {
      return episodes[0]?.id ?? null;
    }

    const states = new Map(
      history.episodes.map(episode => [
        episode.episodeId,
        episode.state,
      ]),
    );

    const lastEpisode = episodes[lastIndex];

    if (states.get(lastEpisode.id) !== WatchState.Completed) {
      return lastEpisode.id;
    }

    return episodes
      .slice(lastIndex + 1)
      .find(episode =>
        states.get(episode.id) !== WatchState.Completed &&
        episode.mediaAssetStatus === this.mediaAssetStatus.Ready
      )?.id ?? null;
  }

  planToWatch(seriesId: number): void {
      if (this.savingWatchState) return;
  
      this.savingWatchState = true;
  
      this.watchHistoryService
        .setSeriesState(seriesId, WatchState.PlanToWatch)
        .pipe(finalize(() => this.savingWatchState = false))
        .subscribe({
          next: () => {
            this.seriesWatchState!.state = WatchState.PlanToWatch;
          },
          error: error => {
            console.error('Could not update watch state:', error);
          },
        });
    }
}
