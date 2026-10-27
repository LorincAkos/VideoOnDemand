import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { HttpService } from '../../../../core/services/http.service';
import { SeriesListDto } from '../../../../shared/dto/series/SeriesListDto';
import { SeriesSearchDto } from '../../../../shared/dto/series/SeriesSearchDto';
import { MatIconModule } from '@angular/material/icon';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';
import { finalize } from 'rxjs';
import { EpisodeDto } from '../../../../shared/dto/episode/EpisodeDto';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-series-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './series-list.component.html',
  styleUrl: './series-list.component.scss',
})
export class SeriesListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<SeriesListDto>();

  displayedColumns = [
    'id',
    'title',
    'releaseDate',
    'genreNames',
    'media',
    'manage',
    'edit',
    'delete',
  ];

  seriesSearch = new SeriesSearchDto();
  mediaFileStatus = MediaFileStatus;

  expandedSeriesId: number | null = null;
  seriesDetails: SeriesDto | null = null;
  selectedSeasonIndex = 0;

  loadingList = false;
  loadingDetails = false;
  listError = '';
  detailsError = '';

  uploadingEpisodeId: number | null = null;
  deletingSeriesId: number | null = null;

  get selectedSeason() {
    return this.seriesDetails?.seasons[this.selectedSeasonIndex] ?? null;
  }

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly dialogService: DialogService,
    private readonly notificationService: NotificationService,
  ) { }

  ngOnInit(): void {
    this.loadSeries();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  loadSeries(): void {
    this.loadingList = true;
    this.listError = '';

    this.httpService.getSeriesList(this.seriesSearch)
      .pipe(finalize(() => this.loadingList = false))
      .subscribe({
        next: series => {
          this.dataSource.data = series;
        },
        error: () => {
          this.listError = 'The series list could not be loaded.';
        },
      });
  }

  toggleEpisodes(id: number): void {
    if (this.expandedSeriesId === id) {
      this.expandedSeriesId = null;
      return;
    }

    this.expandedSeriesId = id;
    this.selectedSeasonIndex = 0;
    this.seriesDetails = null;

    this.loadSeriesDetails(id);
  }

  loadSeriesDetails(id: number): void {
    this.loadingDetails = true;
    this.detailsError = '';

    this.httpService.getSeriesById(id).subscribe({
      next: series => {
        // Ignore responses for a panel that has already been closed or changed.
        if (this.expandedSeriesId !== id) return;

        this.seriesDetails = {
          ...series,
          seasons: [...series.seasons]
            .sort((a, b) => a.seasonNumber - b.seasonNumber)
            .map(season => ({
              ...season,
              episodes: [...season.episodes]
                .sort((a, b) => a.episodeNumber - b.episodeNumber),
            })),
        };

        this.selectedSeasonIndex = 0;
        console.log(this.seriesDetails)
        this.loadingDetails = false;
      },
      error: () => {
        if (this.expandedSeriesId !== id) return;

        this.loadingDetails = false;
        this.detailsError = 'Episode information could not be loaded.';
      },
    });
  }

  selectSeason(index: number): void {
    this.selectedSeasonIndex = index;
  }

  uploadEpisode(seriesId: number, episode: EpisodeDto): void {
    if (
      this.uploadingEpisodeId !== null
    ) {
      return;
    }

    this.uploadingEpisodeId = episode.id;

    this.dialogService.openMediaUpload(episode.mediaAssetId)
      .pipe(finalize(() => this.uploadingEpisodeId = null))
      .subscribe({
        next: success => {
          // Refresh even after cancellation: the server may have changed.
          this.loadSeries();

          if (this.expandedSeriesId === seriesId) {
            this.loadSeriesDetails(seriesId);
          }

          if (success) {
            this.notificationService.show(
              'File uploaded successfully.',
              'success',
            );
          }
        },
        error: () => {
          this.notificationService.show('Failed to upload the file.', 'error');
        },
      });
  }

  onDeleteClick(id: number): void {
    if (
      this.uploadingEpisodeId !== null ||
      this.deletingSeriesId !== null
    ) {
      return;
    }

    this.dialogService.openDeleteConfirmation().subscribe({
      next: confirmed => {
        if (!confirmed) return;

        this.deletingSeriesId = id;

        this.httpService.deleteSeries(id)
          .pipe(finalize(() => this.deletingSeriesId = null))
          .subscribe({
            next: () => {
              if (this.expandedSeriesId === id) {
                this.expandedSeriesId = null;
                this.seriesDetails = null;
              }

              this.loadSeries();
            },
            error: () => {
          this.notificationService.show('Series could not be detected.', 'error');
        },
      });
    },
    error: () => {
        this.notificationService.show('The confirmation dialog could not be opened.', 'error');
      },
    });
  }

  onEditClick(id: number): void {
    this.router.navigate(['/dashboard/series-editor/edit', id]);
  }

  onNewRecordClick(): void {
    this.router.navigate(['/dashboard/series-editor/new']);
  }

  formatDuration(seconds: number): string {
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = Math.floor(seconds % 60);

    return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`;
  }

  back() {
    this.router.navigate(["/dashboard"]);
  }
}
