import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { HttpService } from '../../../../core/services/http.service';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { MovieSearchDto } from '../../../../shared/dto/movie/MovieSearchDto';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute, Router } from '@angular/router';
import { MovieListDto } from '../../../../shared/dto/movie/MovieListDto';
import { DialogService } from '../../../../core/services/dialog.service';
import { filter } from 'rxjs';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-movie-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './movie-list.component.html',
  styleUrl: './movie-list.component.scss',
})
export class MovieListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<MovieListDto>();
  displayedColumns: string[] = [
    'id',
    'title',
    'releaseDate',
    'genreNames',
    'media',
    'edit',
    'delete',
  ];
  movieSearch: MovieSearchDto = new MovieSearchDto();
  mediaFileStatus = MediaFileStatus;

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService  ) {}

  ngOnInit(): void {
    this.httpService.getMovieList(this.movieSearch).subscribe({
      next: (movies) => {
        this.dataSource.data = movies;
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
