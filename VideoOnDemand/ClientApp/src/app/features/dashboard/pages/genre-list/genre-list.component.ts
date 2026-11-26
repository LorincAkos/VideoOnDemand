import { AfterViewInit, Component, inject, OnInit, ViewChild } from '@angular/core';
import { MatIconModule } from '@angular/material/icon';
import { MatPaginatorModule, MatPaginator } from '@angular/material/paginator';
import { MatTableModule, MatTableDataSource } from '@angular/material/table';
import { Router, ActivatedRoute } from '@angular/router';
import { DialogService } from '../../../../core/services/dialog.service';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { GenreService } from '../../../../core/api/genre.service';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-genre-list',
  imports: [MatTableModule, MatPaginatorModule, MatIconModule],
  templateUrl: './genre-list.component.html',
  styleUrl: './genre-list.component.scss',
})
export class GenreListComponent implements OnInit, AfterViewInit {
  @ViewChild(MatPaginator) paginator!: MatPaginator;
  private readonly genreService = inject(GenreService)
  private readonly notificationService = inject(NotificationService);
  private readonly router = inject(Router);
  private readonly dialogService = inject(DialogService);

  dataSource = new MatTableDataSource<GenreDto>();
  displayedColumns: string[] = ['id', 'name', 'edit', 'delete'];
  loadingList: boolean = true;
  loadingError: boolean = false;

  ngOnInit(): void {
    this.loadItems();
  }

  ngAfterViewInit(): void {
    this.dataSource.paginator = this.paginator;
  }

  loadItems() {
    this.genreService.getGenreRange().subscribe({
      next: (genre) => {
        this.dataSource.data = genre;
        this.loadingList = false;
      },
      error: () => this.loadingError = true
    });
  }

  onDeleteClick(id: number) {
    this.dialogService.openDeleteConfirmation().subscribe({
      next: result => {
        if (result) {
          this.genreService.deleteGenre(id).subscribe({
            next: () => {
              this.notificationService.show('Genre deleted succesfully.', 'success')
              this.loadItems()
            },
            error: (err) => {
              this.notificationService.show('Failed to delete genre.', 'error')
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
    this.dialogService.openGenreEditor(id).subscribe({
      next: (success) => {
        if (success) {
          this.notificationService.show('Genre updated succesfully.', 'success')
          this.loadItems()
        } 
      },
      error: (err) => {
        this.notificationService.show('The dialog could not be opened.', 'error');
      },
    });
  }

  onNewRecordClick() {
    this.dialogService.openGenreEditor(undefined).subscribe({
      next: (success) => {
        if (success) {
          this.notificationService.show('Genre added succesfully.', 'success')
          this.loadItems()
        } 
      },
      error: () => {
        this.notificationService.show('The dialog could not be opened.', 'error');
      }
    });
  }

  back() {
    this.router.navigate(["/dashboard"]);
  }
}
