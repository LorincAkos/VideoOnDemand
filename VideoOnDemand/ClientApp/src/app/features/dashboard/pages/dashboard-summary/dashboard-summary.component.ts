import id from '@angular/common/locales/id';
import { Component } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-dashboard-summary',
  imports: [],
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
