import { Component, inject } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { CustomVideoPlayerComponent } from '../../../../shared/components/custom-video-player/custom-video-player.component';

@Component({
  selector: 'app-movie-player',
  imports: [CustomVideoPlayerComponent],
  templateUrl: './movie-player.component.html',
  styleUrl: './movie-player.component.scss'
})
export class MoviePlayerComponent  {
  private readonly route = inject(ActivatedRoute);

  readonly movieId = Number(
    this.route.snapshot.paramMap.get('id')
  );
}
