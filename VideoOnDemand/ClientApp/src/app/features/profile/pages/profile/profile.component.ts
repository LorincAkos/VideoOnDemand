import { Component, inject, OnInit } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { DatePipe } from '@angular/common';
import { CatalogDto } from '../../../../shared/dto/catalogDto';

@Component({
  selector: 'app-profile',
  imports: [
    DatePipe,
    RouterLink,
    MatPaginatorModule,],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit{
  readonly authService = inject(AuthService);
  
  private readonly router = inject(Router);
  
  pageIndex = 0;
  pageSize = 5;
  
  isLoggingOut = false;
  errorMessage = '';
  
  pagedHistory: CatalogDto[] = []
  watchHistory: CatalogDto[] = []

  ngOnInit(): void {
  console.table(this.authService.user())
  }
  // private sortedHistory: WatchHistoryItem[] = [];

  // get pagedHistory(): WatchHistoryItem[] {
  //   const start = this.pageIndex * this.pageSize;

  //   return this.sortedHistory.slice(start, start + this.pageSize);
  // }

  // ngOnChanges(): void {
  //   this.sortedHistory = [...this.watchHistory].sort(
  //     (a, b) =>
  //       new Date(b.watchedAt).getTime() -
  //       new Date(a.watchedAt).getTime(),
  //   );

  //   const lastPage = Math.max(
  //     0,
  //     Math.ceil(this.sortedHistory.length / this.pageSize) - 1,
  //   );

  //   this.pageIndex = Math.min(this.pageIndex, lastPage);
  // }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
  }

  logout(): void {
    if (this.isLoggingOut) return;

    this.isLoggingOut = true;
    this.errorMessage = '';

    this.authService.logout()
      .pipe(finalize(() => this.isLoggingOut = false))
      .subscribe({
        next: () => {
          this.router.navigate(['/home'], {
            replaceUrl: true,
          });
        },
        error: () => {
          this.errorMessage = 'Sign out failed. Please try again.';
        },
      });
  }
}
