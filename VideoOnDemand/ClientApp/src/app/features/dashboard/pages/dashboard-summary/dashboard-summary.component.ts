import { Component } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';
import { DashboardCardComponent } from '../../components/dashboard-card/dashboard-card.component';
import { TitleType } from '../../../../shared/enums/TitleType';

@Component({
  selector: 'app-dashboard-summary',
  imports: [DashboardCardComponent],
  templateUrl: './dashboard-summary.component.html',
  styleUrl: './dashboard-summary.component.scss',
})
export class DashboardSummaryComponent {
  titleType = TitleType;
  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,
  ) {}

  onMediaCreateClick() {
    this.router.navigate(['/dashboard/media-creator'], {});
  }

  onListClick(type: TitleType) {
    if (type == this.titleType.Movie) {
      this.router.navigate(['/dashboard/movie-list']);
    }
    if (type == this.titleType.Series) {
      this.router.navigate(['/dashboard/series-list']);
    }
  }

  onGenreClick() {
    this.router.navigate(['/dashboard/genre-list']);
  }
  
  onMediaAssetClick(){
    this.router.navigate(['/dashboard/media-asset-list']);
  }

  onTranscodeQueueClick(){
    this.router.navigate(['/dashboard/transcode-list']);
  }
}
