import id from '@angular/common/locales/id';
import { Component } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { DashboardCardComponent } from '../../components/dashboard-card/dashboard-card.component';

@Component({
  selector: 'app-dashboard-summary',
  imports: [DashboardCardComponent],
  templateUrl: './dashboard-summary.component.html',
  styleUrl: './dashboard-summary.component.scss'
})
export class DashboardSummaryComponent {

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,) {
  }

  onMediaCreateClick() {
    this.router.navigate(["/dashboard/media-creator"], {})
  }
  
  onListClick(){
    this.router.navigate(["/dashboard/movie-list"], {})
  }
}
