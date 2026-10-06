import id from '@angular/common/locales/id';
import { Component } from '@angular/core';
import { Router, ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-movie-details',
  imports: [],
  templateUrl: './movie-details.component.html',
  styleUrl: './movie-details.component.scss'
})
export class MovieDetailsComponent {

  testId = 5;

  constructor(
    private readonly router: Router,
    private readonly route: ActivatedRoute,) {
  }
  play(){
    this.router.navigate(["/movie/details/player",this.testId])
  }
}
