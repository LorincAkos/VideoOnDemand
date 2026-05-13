import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { VideoPlayerService } from '../../../../core/services/video-player.service';
import { ActivatedRoute } from '@angular/router';

@Component({
  selector: 'app-movie-player',
  imports: [],
  templateUrl: './movie-player.component.html',
  styleUrl: './movie-player.component.scss'
})
export class MoviePlayerComponent implements OnInit{
   @ViewChild('videoPlayer', { static: true })
  videoPlayer!: ElementRef<HTMLVideoElement>;

  movieId:number|null = null;

  constructor(
    private videoPlayerService:VideoPlayerService,
    private route: ActivatedRoute) {}

  ngOnInit(): void {
    this.movieId = Number(this.route.snapshot.paramMap.get('id'));

    this.videoPlayerService.load(
      this.videoPlayer.nativeElement,
      this.movieId
    );
  }

  ngOnDestroy(): void {
    this.videoPlayerService.destroy();
  }
}
