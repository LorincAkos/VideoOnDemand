import { Component, Input } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CatalogDto } from '../../../../shared/dto/catalogDto';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';

@Component({
  selector: 'app-movie-card',
  imports: [],
  templateUrl: './movie-card.component.html',
  styleUrl: './movie-card.component.scss'
})
export class MovieCardComponent {

  @Input() movieInfo?: MovieDto;
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) {}
  showDetails(id: number | undefined){
    if(!id){
      //404 error
      return;
    }
      this.router.navigate(['movie/details'], {
        queryParams: { ...this.route.snapshot.queryParams, id },
      });
    
  }
}
