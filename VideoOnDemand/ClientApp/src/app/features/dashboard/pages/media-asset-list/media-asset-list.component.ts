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

@Component({
  selector: 'app-media-asset-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './media-asset-list.component.html',
  styleUrl: './media-asset-list.component.scss'
})
export class MediaAssetListComponent implements OnInit, AfterViewInit {
@ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<MediaAssetListDto>();
  displayedColumns: string[] = [
    'id',
    'type',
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
}
