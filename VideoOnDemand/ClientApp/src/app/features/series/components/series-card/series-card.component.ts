import { Component, Input } from '@angular/core';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-series-card',
  imports: [],
  templateUrl: './series-card.component.html',
  styleUrl: './series-card.component.scss'
})
export class SeriesCardComponent {
  @Input() seriesInfo?: SeriesDto;
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) { }

  showDetails(id: number | undefined) {
    if (id === null) {
      //404 error
      return;
    }
      this.router.navigate(['series/details'], {
        queryParams: { ...this.route.snapshot.queryParams, id },
      });
    
  }
}
