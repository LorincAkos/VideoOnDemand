import { Component, Input } from '@angular/core';
import { Router } from '@angular/router';
import { MovieInfoDto } from '../../../../shared/dto/movie-info.dto';

@Component({
  selector: 'app-movie-card',
  imports: [],
  templateUrl: './movie-card.component.html',
  styleUrl: './movie-card.component.scss'
})
export class MovieCardComponent {

  @Input() movieInfo?: MovieInfoDto;
  constructor(private router: Router) {}
  onPlay(){
    this.router.navigate(['/player',this.movieInfo?.id]);
  }
}
