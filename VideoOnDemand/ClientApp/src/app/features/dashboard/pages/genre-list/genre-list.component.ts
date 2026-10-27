import { AfterViewInit, Component, OnInit, ViewChild } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { HttpService } from '../../../../core/services/http.service';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';

@Component({
  selector: 'app-genre-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './genre-list.component.html',
  styleUrl: './genre-list.component.scss',
})
export class GenreListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;

  dataSource = new MatTableDataSource<GenreDto>();
  displayedColumns: string[] = ['id', 'name', 'edit', 'delete'];
  loadingList:boolean = true;
  loadingError:boolean = false;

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
        this.loadingList = false;
      },
      error:() => this.loadingError = true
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
    this.dialogService.openGenreEditor(id).subscribe({
      next: (success) => {
        if (success) {
          console.log('Updated successfully.');
        } else {
          console.log('Update failed.');
        }
      },
      error: (err) => console.error(err),
    });
  }

  onNewRecordClick() {
    this.dialogService.openGenreEditor(undefined).subscribe({
      next: (success) => {
        if (success) {
          console.log('Created successfully.');
        } else {
          console.log('Create failed.');
        }
      },
      error: (err) => console.error(err),
    });
  }

   back() {
    this.router.navigate(["/dashboard"]);
  }
}
