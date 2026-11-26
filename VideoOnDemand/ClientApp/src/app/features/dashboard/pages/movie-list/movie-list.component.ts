import { AfterViewInit, Component, inject, OnInit, signal, ViewChild } from '@angular/core';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute, Router } from '@angular/router';
import { MovieListDto } from '../../../../shared/dto/movie/MovieListDto';
import { DialogService } from '../../../../core/services/dialog.service';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';
import { MovieService } from '../../../../core/api/movie.service';
import { MatFormField, MatLabel } from '@angular/material/form-field';
import { MatSelect, MatOption, MatSelectChange } from '@angular/material/select';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { FormsModule } from '@angular/forms';
import { GenreService } from '../../../../core/api/genre.service';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-movie-list',
  imports: [MatTableModule,
    FormsModule,
    MatPaginatorModule,
    MatIconModule,
    MatFormField,
    MatLabel,
    MatSelect,
    MatOption],
  templateUrl: './movie-list.component.html',
  styleUrl: './movie-list.component.scss',
})
export class MovieListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  private readonly movieService = inject(MovieService)
  private readonly router = inject(Router)
  private readonly route = inject(ActivatedRoute)
  private readonly dialogService = inject(DialogService)
  private readonly genreService = inject(GenreService)
  private readonly notificationService = inject(NotificationService);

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

  readonly searchTerm = signal('');
  readonly pageIndex = signal(0);
  readonly pageSize = signal(12);
  genres: GenreDto[] = [];

  selectedGenreIds: number[] = [];

  mediaFileStatus = MediaFileStatus;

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
    this.movieService.getMovieList(
      {
        title: this.searchTerm(),
        genreIds: this.selectedGenreIds,
        pageIndex: this.pageIndex(),
        pageSize: this.pageSize()
      }).subscribe({
        next: (result) => {
          this.dataSource.data = result;
        },
        error: (err) => {
          console.error(err)
        },
      })
  }

  onDeleteClick(id: number) {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: result => {
        if (result) {
          this.movieService.deleteMovie(id).subscribe({
            next: () => {
              this.notificationService.show('Movie removed succesfully.', 'success');
              this.loadItems();
            },
            error: (err) => {
              this.notificationService.show('Movie could not be detected.', 'error');
            }
          });
        }
      },
      error: (error) => {
        this.notificationService.show('The confirmation dialog could not be opened.', 'error');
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
        
        this.loadItems();
      },
      error: (error) => {
        this.notificationService.show('The uplaod dialog could not be opened.', 'error');
      },
    });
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
