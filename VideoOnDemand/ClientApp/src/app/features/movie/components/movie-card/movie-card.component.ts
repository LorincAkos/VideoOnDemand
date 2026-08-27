import { Component, Input } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CatalogDto } from '../../../../shared/dto/catalogDto';

@Component({
  selector: 'app-movie-card',
  imports: [],
  templateUrl: './movie-card.component.html',
  styleUrl: './movie-card.component.scss'
})
export class MovieCardComponent {

  @Input() movieInfo?: CatalogDto;
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) {}
  showDetails(id: number){
    this.router.navigate(['movie/details'], {
      queryParams: { ...this.route.snapshot.queryParams, id },
    });
  }
}
