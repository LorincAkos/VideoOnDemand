import { Component } from '@angular/core';

@Component({
  selector: 'app-video-not-found',
  imports: [],
  templateUrl: './video-not-found.component.html',
  styleUrl: './video-not-found.component.scss'
})
export class VideoNotFoundComponent {

  message = history.state.message ?? 'An unexpected error occured';
}
