import { Component, ElementRef, OnInit, ViewChild } from '@angular/core';
import { VideoPlayerService } from '../../../../core/services/video-player.service';
import { ActivatedRoute, Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';

@Component({
  selector: 'app-movie-player',
  imports: [],
  templateUrl: './movie-player.component.html',
  styleUrl: './movie-player.component.scss'
})
export class MoviePlayerComponent implements OnInit {
  @ViewChild('videoPlayer', { static: true })
  videoPlayer!: ElementRef<HTMLVideoElement>;

  movieId: number | null = null;
  errorMessage: string | null = null;

  constructor(
    private readonly videoPlayerService: VideoPlayerService,
    private readonly route: ActivatedRoute,
    private readonly router: Router) {
    this.videoPlayerService.error$
      .pipe(takeUntilDestroyed())
      .subscribe(error => {
        if (error === 'Video not found') {
          router.navigate(['/error/video-not-found'], {
            state: { message: error }
          })
        }
      });
  }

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
