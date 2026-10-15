import { Component, ViewChild } from '@angular/core';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { HttpService } from '../../../../core/services/http.service';
import { MovieListDto } from '../../../../shared/dto/MovieListDto';
import { MovieSearchDto } from '../../../../shared/dto/MovieSearchDto';
import { SeriesListDto } from '../../../../shared/dto/SeriesListDto';
import { SeriesSearchDto } from '../../../../shared/dto/SeriesSearchDto';
import { MatIconModule } from '@angular/material/icon';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';

@Component({
  selector: 'app-series-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './series-list.component.html',
  styleUrl: './series-list.component.scss',
})
export class SeriesListComponent {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<SeriesListDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'releaseDate',
    'genreNames',
    'media',
    'edit',
    'delete',
  ];
  seriesSearch: SeriesSearchDto = new SeriesSearchDto();
  mediaFileStatus = MediaFileStatus;

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService,
  ) {}

  ngOnInit(): void {
    this.httpService.getSeriesList(this.seriesSearch).subscribe({
      next: (series) => {
        // this.dataSource.data = series;
        const x = series;
        x[0].mediaFile = MediaFileStatus.Uploaded;
        x[1].mediaFile = MediaFileStatus.Missing;
        this.dataSource.data = x;
      },
    });
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  onDeleteClick(id: number) {
    this.httpService.deleteMovie(id).subscribe({
      next: () => console.log('Deleted successfully.'),
      error: (err) => console.error(err),
    });
  }
  onEditClick(id: number) {
    this.router.navigate(['/dashboard/series-editor'], {
      queryParams: { ...this.route.snapshot.queryParams, id },
    });
  }
  onNewRecordClick() {
    this.router.navigate(['/dashboard/series-editor']);
  }
  uploadFile(id: number) {
    this.dialogService.openMediaUpload(id).subscribe({
      next: (success) => {
        if (success) {
          console.log('Uploaded successfully.');
        } else {
          console.log('Upload failed or cancelled');
        }
      },
      error: (error) => {
        console.error('Dialog observable error:', error);
      },
    });
  }
}
