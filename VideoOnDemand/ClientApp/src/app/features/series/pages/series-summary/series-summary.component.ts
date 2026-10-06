import { Component } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';

@Component({
  selector: 'app-series-summary',
  imports: [],
  templateUrl: './series-summary.component.html',
  styleUrl: './series-summary.component.scss'
})
export class SeriesSummaryComponent {


  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,) {
  }

  test(id:number){
    this.router.navigate(["/series/details"], {
      queryParams: { ...this.route.snapshot.queryParams, id:id },
    })
  }
}
