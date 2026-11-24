import { AfterViewInit, Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { SeriesListDto } from '../../../../shared/dto/series/SeriesListDto';
import { SeriesSearchDto } from '../../../../shared/dto/series/SeriesSearchDto';
import { MatIconModule } from '@angular/material/icon';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';
import { finalize } from 'rxjs';
import { EpisodeDto } from '../../../../shared/dto/episode/EpisodeDto';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { NotificationService } from '../../../../core/services/notification.service';
import { MediaAssetStatus } from '../../../../shared/enums/MediaAssetStatus';
import { SeriesService } from '../../../../core/api/series.service';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatSelect, MatOption, MatSelectChange } from '@angular/material/select';
import { FormsModule } from '@angular/forms';
import { GenreService } from '../../../../core/api/genre.service';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { MediaAssetService } from '../../../../core/api/media-asset.service';

@Component({
  selector: 'app-series-list',
  imports: [FormsModule, MatTableModule, MatPaginatorModule, MatIconModule, MatFormField, MatLabel, MatSelect, MatOption],
  templateUrl: './series-list.component.html',
  styleUrl: './series-list.component.scss',
})
export class SeriesListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  private readonly seriesService = inject(SeriesService)
  private readonly mediaAssetService = inject(MediaAssetService)
  private readonly genreService = inject(GenreService)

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

  mediaFileStatus = MediaFileStatus;
  mediaAssetStatus = MediaAssetStatus;

  expandedSeriesId: number | null = null;
  seriesDetails: SeriesDto | null = null;
  selectedSeasonIndex = 0;

  loadingList = false;
  loadingDetails = false;
  listError = '';
  detailsError = '';

  readonly searchTerm = signal('');
  readonly selectedGenre = signal('');

  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);

  genres: GenreDto[] = [];
  selectedGenreIds: number[] = [];

  uploadingEpisodeId: number | null = null;

  get selectedSeason() {
    return this.seriesDetails?.seasons[this.selectedSeasonIndex] ?? null;
  }

  constructor(
    private readonly router: Router,
    private readonly dialogService: DialogService,
    private readonly notificationService: NotificationService,
  ) { }

  ngOnInit(): void {
    this.genreService.getGenreRange().subscribe({
      next: (genres) => {
        this.genres = genres;
      },
    });
    this.loadItems();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  loadItems() {
    this.seriesService.getSeriesList(
      {
        title: this.searchTerm(),
        genreIds: this.selectedGenreIds,
        pageIndex: this.pageIndex(),
        pageSize: this.pageSize()
      }).pipe(finalize(() => this.loadingList = false))
      .subscribe({
        next: result => {
          this.dataSource.data = result.items;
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

    this.seriesService.getSeriesById(id).subscribe({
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
    this.uploadingEpisodeId = episode.id;

    this.dialogService.openMediaUpload(episode.mediaAssetId)
      .pipe(finalize(() => this.uploadingEpisodeId = null))
      .subscribe({
        next: success => {
          // Refresh even after cancellation: the server may have changed.
          this.loadItems();

          if (this.expandedSeriesId === seriesId) {
            this.loadSeriesDetails(seriesId);
          }
        },
        error: (err) => {
          console.error(err);
        },
      });
  }

  removeEpisodeFiles(seriesId: number, episode: EpisodeDto) {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: result => {
        if (result) {
          this.mediaAssetService.deleteMediaAssetFiles(episode.mediaAssetId).subscribe({
            next: () => {
              this.notificationService.show('Files deleted succesfully.', 'success')
              this.loadItems()

              if (this.expandedSeriesId === seriesId) {
                this.loadSeriesDetails(seriesId);
              }
            },
            error: () =>
              this.notificationService.show('Failed to delete files.', 'error'),
          });
        }
      },
      error: (error) => {
        this.notificationService.show('The confirmation dialog could not be opened.', 'error');
      },
    })
  }
  onDeleteClick(id: number): void {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: confirmed => {
        if (!confirmed) return;


        this.seriesService.deleteSeries(id)
          .subscribe({
            next: () => {
              if (this.expandedSeriesId === id) {
                this.expandedSeriesId = null;
                this.seriesDetails = null;
              }

              this.loadItems();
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

  formatDuration(seconds: number | undefined): string {
    if (seconds === undefined) return 'Unknown'
    const minutes = Math.floor(seconds / 60);
    const remainingSeconds = Math.floor(seconds % 60);

    return `${minutes}:${remainingSeconds.toString().padStart(2, '0')}`;
  }

  back() {
    this.router.navigate(["/dashboard"]);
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
