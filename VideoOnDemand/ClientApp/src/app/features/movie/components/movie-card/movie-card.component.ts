import { Component, computed, input, Input } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { CatalogDto } from '../../../../shared/dto/catalogDto';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { toDate } from '../../../../shared/utils/utils';
import { DatePipe } from '@angular/common';

@Component({
  selector: 'app-movie-card',
  imports: [DatePipe],
  templateUrl: './movie-card.component.html',
  styleUrl: './movie-card.component.scss'
})
export class MovieCardComponent {

  @Input() movieInfo?: MovieDto;
  movie = input.required<MovieDto>();
  readonly fallbackImage = 'assets/images/media-placeholder.jpg';

  releaseDate = computed( () => {
    return toDate(this.movie().releaseDate)
  })
  constructor(private router: Router,
    private readonly route: ActivatedRoute,) { }
  showDetails(id: number | undefined) {
    if (!id) {
      //404 error
      return;
    }
    this.router.navigate(['movie/details/'+id]);
  }
}
