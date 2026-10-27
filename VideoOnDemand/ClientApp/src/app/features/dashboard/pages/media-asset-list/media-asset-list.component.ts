import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MediaAssetListDto } from '../../../../shared/dto/mediaAsset/MediaAssetListDto';
import { HttpService } from '../../../../core/services/http.service';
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

@Component({
  selector: 'app-media-asset-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule, DatePipe],
  templateUrl: './media-asset-list.component.html',
  styleUrl: './media-asset-list.component.scss'
})
export class MediaAssetListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<MediaAssetListDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'type',
    'status',
    'log',
    'action'
  ];


  logsByAsset = new Map<number, TranscodeJobDto[]>();
  loadingLogs = new Set<number>();
  logErrors = new Map<number, string>();

  mediaAssetStatus = MediaAssetStatus;
  titleType = TitleType;
  transcodeStatus = TranscodeStatus;

  expandedMediaAssetId: number | null = null;

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService,
    public readonly notificationService: NotificationService
  ) { }

  ngOnInit(): void {
    this.httpService.getMediaAssetList().subscribe({
      next: (mediaAssets) => {
        this.dataSource.data = mediaAssets;
        console.table(mediaAssets)
      },
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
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

    this.httpService.getTranscodeJobsByMediaAssetId(mediaAssetId).subscribe({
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
    this.httpService.forceTranscode(mediaAssetId).subscribe({
      next: (result) => {
        console.log(result);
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
        if (success) {
          console.log('Uploaded successfully.')
        } else {
          console.log('Upload failed or cancelled');
        }
      },
      error: (error) => {
        console.error('Dialog observable error:', error);
      },
    });
  }

  back() {
    this.router.navigate(["/dashboard"]);
  }
}
