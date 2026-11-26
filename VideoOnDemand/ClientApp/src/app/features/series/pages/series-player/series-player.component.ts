import { Component, DestroyRef, inject } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { map, distinctUntilChanged, tap, switchMap } from 'rxjs';
import { EpisodeDto } from '../../../../shared/dto/episode/EpisodeDto';
import { SeasonDto } from '../../../../shared/dto/season/SeasonDto';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { CustomVideoPlayerComponent } from '../../../../shared/components/custom-video-player/custom-video-player.component';
import { SeriesService } from '../../../../core/api/series.service';
import { MediaAssetStatus } from '../../../../shared/enums/MediaAssetStatus';
import { MatFormField } from '@angular/material/form-field';
import { MatSelect, MatOption } from '@angular/material/select';
interface EpisodeEntry {
  season: SeasonDto;
  episode: EpisodeDto;
}
@Component({
  selector: 'app-series-player',
  imports: [CustomVideoPlayerComponent, MatFormField, MatSelect, MatOption],
  templateUrl: './series-player.component.html',
  styleUrl: './series-player.component.scss'
})
export class SeriesPlayerComponent {
  private readonly destroyRef = inject(DestroyRef);
  private readonly seriesService = inject(SeriesService)
  private readonly route = inject(ActivatedRoute)
  private readonly router = inject(Router)

  seriesId: number | null = null;
  episodeId: number | null = null;

  series: SeriesDto | null = null;
  selectedSeasonId: number | null = null;

  loading = true;
  errorMessage: string | null = null;
  MediaAssetStatus = MediaAssetStatus;

  private episodeEntries: EpisodeEntry[] = [];

  get selectedSeason(): SeasonDto | null {
    return this.series?.seasons.find(
      season => season.id === this.selectedSeasonId,
    ) ?? null;
  }

  get currentEntry(): EpisodeEntry | null {
    return this.episodeEntries.find(
      entry => entry.episode.id === this.episodeId,
    ) ?? null;
  }

  get currentEpisode(): EpisodeDto | null {
    return this.currentEntry?.episode ?? null;
  }

  get previousEntry(): EpisodeEntry | null {
    const index = this.currentEpisodeIndex;

    return index > 0 ? this.episodeEntries[index - 1] : null;
  }

  get nextEntry(): EpisodeEntry | null {
    const index = this.currentEpisodeIndex;

    return index >= 0
      ? this.episodeEntries[index + 1] ?? null
      : null;
  }

  private get currentEpisodeIndex(): number {
    return this.episodeEntries.findIndex(
      entry => entry.episode.id === this.episodeId,
    );
  }

  ngOnInit(): void {
    this.route.paramMap
      .pipe(
        map(params => Number(params.get('seriesId'))),
        distinctUntilChanged(),
        tap(() => {
          this.loading = true;
          this.errorMessage = null;
          this.series = null;
          this.episodeEntries = [];
          this.selectedSeasonId = null;
        }),
        switchMap(seriesId => {
          if (!Number.isInteger(seriesId) || seriesId <= 0) {
            throw new Error('Invalid series ID.');
          }

          this.seriesId = seriesId;

          return this.seriesService.getSeriesById(seriesId);
        }),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe({
        next: series => {
          this.series = {
            ...series,
            seasons: [...series.seasons]
              .sort((a, b) => a.seasonNumber - b.seasonNumber)
              .map(season => ({
                ...season,
                episodes: [...season.episodes]
                  .sort((a, b) => a.episodeNumber - b.episodeNumber,
                  ),
              })),
          };

          this.episodeEntries = this.series.seasons.flatMap(season =>
            season.episodes
              .filter(episode => episode.mediaAssetStatus === MediaAssetStatus.Ready)
              .map(episode => ({ season, episode })),
          );

          this.loading = false;
          this.loadCurrentEpisode();
        },
        error: () => {
          this.loading = false;
          this.errorMessage = 'The series could not be loaded.';
        },
      });

    this.route.paramMap
      .pipe(
        map(params => Number(params.get('id'))),
        distinctUntilChanged(),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(episodeId => {
        this.episodeId = episodeId;

        if (!this.loading && this.series) {
          this.loadCurrentEpisode();
        }
      });
  }

  private loadCurrentEpisode(): void {
    const seriesId = Number(
      this.route.snapshot.paramMap.get('seriesId')
    );

    const episodeId = Number(
      this.route.snapshot.paramMap.get('id')
    );

    if (!this.series || this.series.id !== seriesId) {
      return;
    }

    this.episodeId = episodeId;

    const entry = this.currentEntry;

    if (!entry) {
      this.errorMessage = 'This episode was not found in the series.';
      this.selectedSeasonId = this.series.seasons.find(s => s.episodes.find(e => e.id == episodeId))?.id ?? null
      return;
    }
    else {
      this.errorMessage = null;
      this.selectedSeasonId = entry.season.id;
    }
  }

  selectSeason(seasonId: number): void {
    this.selectedSeasonId = Number(seasonId);
  }

  playEpisode(episode: EpisodeDto): void {
    if (this.seriesId === null || episode.id === this.episodeId) {
      return;
    }

    this.router.navigate([
      '/series',
      this.seriesId,
      'player',
      episode.id,
    ]);
  }

  playPrevious(): void {
    const entry = this.previousEntry;

    if (entry) {
      this.playEpisode(entry.episode);
    }
  }

  playNext(): void {
    const entry = this.nextEntry;

    if (entry) {
      this.playEpisode(entry.episode);
    }
  }

  back(): void {
    if(this.series){
      this.router.navigate(['series/' + this.series.id + '/details']);
      return
    }
    this.router.navigate(['/series']);
  }

  formatDuration(seconds: number): string {
    const totalSeconds = Math.max(0, Math.floor(seconds));
    const hours = Math.floor(totalSeconds / 3600);
    const minutes = Math.floor((totalSeconds % 3600) / 60);
    const remainingSeconds = totalSeconds % 60;

    if (hours > 0) {
      return `${hours}:${minutes.toString().padStart(2, '0')}:${remainingSeconds
        .toString()
        .padStart(2, '0')}`;
    }

    return `00:${minutes.toString().padStart(2, '0')}:${remainingSeconds.toString().padStart(2, '0')}`;
  }
}
