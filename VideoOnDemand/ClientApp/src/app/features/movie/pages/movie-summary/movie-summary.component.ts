import { Component, OnInit } from '@angular/core';
import { MovieCardComponent } from "../../components/movie-card/movie-card.component";
import { CatalogDto } from '../../../../shared/dto/catalogDto';
import { MovieDto } from '../../../../shared/dto/movie/MovieDto';
import { HttpService } from '../../../../core/services/http.service';
import { MovieSearchDto } from '../../../../shared/dto/movie/MovieSearchDto';

@Component({
  selector: 'app-movie-summary',
  imports: [MovieCardComponent],
  templateUrl: './movie-summary.component.html',
  styleUrl: './movie-summary.component.scss'
})
export class MovieSummaryComponent implements OnInit {

  movies: MovieDto[] = []
  movieSearch : MovieSearchDto = new MovieSearchDto();

  constructor(private readonly httpService: HttpService) { }
  
  ngOnInit(): void {
    this.httpService.getMovieRange(this.movieSearch).subscribe({
      next: (movies) => {
        this.movies = movies;
      }
    })

  }


}
