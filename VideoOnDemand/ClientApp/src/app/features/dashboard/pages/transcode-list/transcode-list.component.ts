import { AfterViewInit, Component, DestroyRef, inject, OnInit, ViewChild } from '@angular/core';
import { TranscodeQueueDto } from '../../../../shared/dto/mediaAsset/TranscodeQueueDto';
import { HttpService } from '../../../../core/services/http.service';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { TitleType } from '../../../../shared/enums/TitleType';
import { MatIconModule } from '@angular/material/icon';
import { TranscodeQueueStatus } from '../../../../shared/enums/TranscodeQueueStatus';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { timer, exhaustMap, catchError, EMPTY } from 'rxjs';

@Component({
  selector: 'app-transcode-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './transcode-list.component.html',
  styleUrl: './transcode-list.component.scss'
})
export class TranscodeListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<TranscodeQueueDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'type',
    'forced',
    'status',
    'action'
  ];

  transcodeQueueStatus = TranscodeQueueStatus;
  titleType = TitleType;
  private readonly destroyRef = inject(DestroyRef);
  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService,
  ) { }

  ngOnInit(): void {
    timer(0, 5000)
      .pipe(
        exhaustMap(() =>
          this.httpService.getTranscodeQueue().pipe(
            catchError(error => {
              console.error('Failed to refresh transcode queue:', error);
              return EMPTY;
            }),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(queue => {
        this.dataSource.data = queue;
      });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  onForceClick(mediaAssetId: number) {
    this.httpService.forceTranscode(mediaAssetId).subscribe({
      next: (result) => {
        console.log(result);
      },
      error: (err) => {
        console.log(err.status)
      },
    })
  }

  back() {
    this.router.navigate(["/dashboard"]);
  }
}
