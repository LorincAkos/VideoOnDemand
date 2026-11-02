import { Component, inject, OnInit } from '@angular/core';
import { MatPaginatorModule, PageEvent } from '@angular/material/paginator';
import { Router, RouterLink } from '@angular/router';
import { finalize } from 'rxjs';
import { AuthService } from '../../../../core/services/auth.service';
import { WatchListItemDto } from '../../../../shared/dto/watchHistory/WatchListItemDto';
import { WatchState } from '../../../../shared/enums/WatchState';
import { WatchHistoryService } from '../../../../core/api/watch-history.service';
import { ItemCardComponent } from '../../../../shared/components/item-card/item-card.component';

@Component({
  selector: 'app-profile',
  imports: [
    RouterLink,
    MatPaginatorModule,
    ItemCardComponent
],
  templateUrl: './profile.component.html',
  styleUrl: './profile.component.scss'
})
export class ProfileComponent implements OnInit {
  readonly authService = inject(AuthService);
  readonly watchHistoryService = inject(WatchHistoryService);
  private readonly router = inject(Router);

  pageIndex = 0;
  pageSize = 5;

  isLoggingOut = false;
  errorMessage = '';
  items: WatchListItemDto[] = [];
  totalCount = 0;
  WatchState = WatchState

  selectedState: WatchState | null = null;

  ngOnInit(): void {
  }

 toggleList(state: WatchState): void {
    this.items = [];
    this.totalCount = 0;
    this.errorMessage = '';
    this.pageIndex = 0;

    if (this.selectedState === state) {
      this.selectedState = null;
      return;
    }
    this.selectedState = state;
    this.loadItems();
  }
  loadItems(){
    if (this.selectedState !== null) { 
      this.watchHistoryService.getRange({
        state: this.selectedState,
        pageIndex: this.pageIndex,
        pageSize: this.pageSize,
      }).subscribe({
        next: result => {
          this.items = result.items;
          this.totalCount = result.totalCount;
          
        },
      });
    }
  }

  onPageChange(event: PageEvent): void {
    this.pageIndex = event.pageIndex;
    this.pageSize = event.pageSize;
    this.loadItems()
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
