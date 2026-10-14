import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { HttpService } from '../../../../core/services/http.service';
import { MovieDto } from '../../../../shared/dto/MovieDto';
import { MovieSearchDto } from '../../../../shared/dto/MovieSearchDto';
import { MatTableDataSource, MatTableModule } from '@angular/material/table';
import { MatPaginator, MatPaginatorModule } from '@angular/material/paginator';
import { MatIconModule } from '@angular/material/icon';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-movie-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './movie-list.component.html',
  styleUrl: './movie-list.component.scss',
})
export class MovieListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<MovieDto>();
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

  constructor(private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,) { }

  ngOnInit(): void {
    this.httpService.getMovieRange(this.movieSearch).subscribe({
      next: (movies) => {
        this.dataSource.data = movies;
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
    this.router.navigate(["/dashboard/movie-editor"], {
      queryParams: { ...this.route.snapshot.queryParams, id },
    })
  }
  onNewRecordClick(){
    this.router.navigate(["/dashboard/movie-editor"])
  }
}
