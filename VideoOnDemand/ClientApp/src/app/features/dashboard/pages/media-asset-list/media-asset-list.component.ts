import { AfterViewInit, Component, inject, OnInit, ViewChild } from '@angular/core';
import { MediaAssetListDto } from '../../../../shared/dto/mediaAsset/MediaAssetListDto';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { MediaAssetStatus } from '../../../../shared/enums/MediaAssetStatus';
import { MatIconModule } from '@angular/material/icon';
import { TitleType } from '../../../../shared/enums/TitleType';
import { TranscodeStatus } from '../../../../shared/enums/TranscodeStatus';
import { TranscodeJobDto } from '../../../../shared/dto/transcodeJob/TranscodeJobDto';
import { DatePipe } from '@angular/common';
import { NotificationService } from '../../../../core/services/notification.service';
import { MediaAssetService } from '../../../../core/api/media-asset.service';
import { TranscodeJobService } from '../../../../core/api/transcode-job.service';

@Component({
  selector: 'app-media-asset-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule, DatePipe],
  templateUrl: './media-asset-list.component.html',
  styleUrl: './media-asset-list.component.scss'
})
export class MediaAssetListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  private readonly mediaAssetService = inject(MediaAssetService)
  private readonly transcodeJobService = inject(TranscodeJobService)
  private readonly router = inject(Router)
  private readonly dialogService = inject(DialogService)
  private readonly notificationService = inject(NotificationService)

  dataSource = new MatTableDataSource<MediaAssetListDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'type',
    'status',
    'log',
    'action',
    'delete',
  ];


  logsByAsset = new Map<number, TranscodeJobDto[]>();
  loadingLogs = new Set<number>();
  logErrors = new Map<number, string>();

  mediaAssetStatus = MediaAssetStatus;
  titleType = TitleType;
  transcodeStatus = TranscodeStatus;

  expandedMediaAssetId: number | null = null;

  ngOnInit(): void {
    this.loadMediaAssets();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  loadMediaAssets() {
    this.mediaAssetService.getMediaAssetList().subscribe({
      next: (mediaAssets) => {
        this.dataSource.data = mediaAssets;
      },
    });
  }
  toggleLogs(mediaAssetId: number): void {
    if (this.expandedMediaAssetId === mediaAssetId) {
      this.expandedMediaAssetId = null;
      return;
    }

    this.expandedMediaAssetId = mediaAssetId;

    if (
      !this.logsByAsset.has(mediaAssetId) &&
      !this.loadingLogs.has(mediaAssetId)
    ) {
      this.loadLogs(mediaAssetId);
    }
  }

  loadLogs(mediaAssetId: number): void {
    if (this.loadingLogs.has(mediaAssetId)) return;

    this.loadingLogs.add(mediaAssetId);
    this.logErrors.delete(mediaAssetId);

    this.transcodeJobService.getTranscodeJobsByMediaAssetId(mediaAssetId).subscribe({
      next: logs => {
        this.logsByAsset.set(
          mediaAssetId,
          [...logs].sort(
            (a, b) =>
              new Date(b.createdAt).getTime() -
              new Date(a.createdAt).getTime(),
          ),
        );

        this.loadingLogs.delete(mediaAssetId);
      },
      error: () => {
        this.logErrors.set(
          mediaAssetId,
          'The transcode logs could not be loaded.',
        );

        this.loadingLogs.delete(mediaAssetId);
      },
    });
  }

  onForceClick(mediaAssetId: number) {
    this.mediaAssetService.forceTranscode(mediaAssetId).subscribe({
      next: (result) => {
        console.log(result);
        this.loadMediaAssets()
        this.loadLogs(mediaAssetId);
        this.notificationService.show('Transcode request sent succesfully.', 'success')
      },
      error: (err) => {
        console.log(err.status)
        this.notificationService.show('Failed to send transcode request.', 'error')
      },
    })
  }

  uploadFile(id: number) {
    this.dialogService.openMediaUpload(id).subscribe({
      next: (success) => {
        this.loadMediaAssets();

      },
      error: (error) => {
        this.notificationService.show('The uplaod dialog could not be opened.', 'error');
      },
    });
  }

  back() {
    this.router.navigate(["/dashboard"]);
  }

  onDeleteClick(id: number) {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: result => {
        if (result) {
          this.mediaAssetService.deleteMediaAssetFiles(id).subscribe({
            next: () => {
              this.notificationService.show('Files deleted succesfully.', 'success')
              this.loadMediaAssets()
              this.logsByAsset.delete(id);
            },
            error: (err) =>
              this.notificationService.show('Failed to delete files.', 'error'),
          });
        }
      },
      error: (error) => {
        this.notificationService.show('The confirmation dialog could not be opened.', 'error');
      },
    })
  }
}
