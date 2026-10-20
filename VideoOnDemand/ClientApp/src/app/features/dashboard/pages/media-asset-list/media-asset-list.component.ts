import { Component, ViewChild } from '@angular/core';
import { MediaAssetListDto } from '../../../../shared/dto/mediaAsset/mediaAssetListDto';
import { HttpService } from '../../../../core/services/http.service';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { MediaAssetStatus } from '../../../../shared/enums/MediaAssetStatus';
import { MatIconModule } from '@angular/material/icon';
import { TitleType } from '../../../../shared/enums/TitleType';

@Component({
  selector: 'app-media-asset-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './media-asset-list.component.html',
  styleUrl: './media-asset-list.component.scss'
})
export class MediaAssetListComponent {
@ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<MediaAssetListDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'status',
    'log',
  ];

  mediaAssetStatus = MediaAssetStatus;
  titleType = TitleType;

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService,
  ) {}

  ngOnInit(): void {
    this.httpService.getMediaAssetList().subscribe({
      next: (mediaAssets) => {
        this.dataSource.data = mediaAssets;
      },
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  onDeleteClick(id: number) {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: result => {
        if (result) {
          this.httpService.deleteMovie(id).subscribe({
            next: () => console.log('Deleted successfully.'),
            error: (err) => console.error(err),
          });
        }
      },
      error: (error) => {
        console.error('Delete dialog error:', error);
      },
    })
  }
  onEditClick(id: number) {
    this.router.navigate(['/dashboard/movie-editor'], {
      queryParams: { ...this.route.snapshot.queryParams, id },
    });
  }
  onNewRecordClick() {
    this.router.navigate(['/dashboard/movie-editor']);
  }
}
