import { Component, ViewChild } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { HttpService } from '../../../../core/services/http.service';
import { MovieListDto } from '../../../../shared/dto/MovieListDto';
import { MovieSearchDto } from '../../../../shared/dto/MovieSearchDto';
import { MediaFileStatus } from '../../../../shared/enums/MediaFileStatus';
import { GenreDto } from '../../../../shared/dto/GenreDto';

@Component({
  selector: 'app-genre-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './genre-list.component.html',
  styleUrl: './genre-list.component.scss',
})
export class GenreListComponent {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<GenreDto>();
  displayedColumns: string[] = [
    'id',
    'name',
    'edit',
    'delete',
  ];

  constructor(
    private readonly httpService: HttpService,
    private readonly router: Router,
    private readonly route: ActivatedRoute,
    private readonly dialogService: DialogService,
  ) {}

  ngOnInit(): void {
    this.httpService.getGenreRange().subscribe({
      next: (genre) => {
        this.dataSource.data = genre;
      },
    });
  }
  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  onDeleteClick(id: number) {
    this.httpService.deleteGenre(id).subscribe({
      next: () => console.log('Deleted successfully.'),
      error: (err) => console.error(err),
    });
  }
  onEditClick(id: number) {
  }
  onNewRecordClick() {
  }
}
