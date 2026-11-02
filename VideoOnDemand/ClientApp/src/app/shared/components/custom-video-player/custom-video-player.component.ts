import { AfterViewInit, Component, ElementRef, HostListener, inject, Input, OnChanges, OnDestroy, ViewChild } from '@angular/core';
import { VideoPlayerService } from '../../../core/api/video-player.service';
import { AsyncPipe } from '@angular/common';
import { WatchHistoryService } from '../../../core/api/watch-history.service';
import { Subscription, Subject, concatMap, timeout, catchError, EMPTY } from 'rxjs';

@Component({
  selector: 'app-custom-video-player',
  imports: [AsyncPipe],
  templateUrl: './custom-video-player.component.html',
  styleUrl: './custom-video-player.component.scss'
})
export class CustomVideoPlayerComponent implements AfterViewInit, OnChanges, OnDestroy {
  @Input({ required: true }) id!: number;

  @ViewChild('videoPlayer')
  videoPlayer!: ElementRef<HTMLVideoElement>;

  @ViewChild('playerContainer')
  playerContainer!: ElementRef<HTMLDivElement>;

  @ViewChild('playerControls')
  playerControls!: ElementRef<HTMLDivElement>;

  readonly videoPlayerService = inject(VideoPlayerService);

  private readonly watchHistoryService = inject(WatchHistoryService);

  isPaused = true;
  isMuted = false;
  volume = 1;

  currentTime = 0;
  duration = 0;

  isFullscreen = false;
  controlsVisible = true;
  qualityMenuOpen = false;

  private controlsTimer?: ReturnType<typeof setTimeout>;
  private progressTimer?: ReturnType<typeof setInterval>;
  private seekTimer?: ReturnType<typeof setTimeout>;

  private progressRequest?: Subscription;

  private activeId: number | null = null;
  private hasPlayed = false;
  private lastQueuedPosition = -1;

  private readonly saves = new Subject<{
    id: number;
    positionInSeconds: number;
    ended: boolean;
  }>();

  constructor() {
    this.saves.pipe(
      concatMap(save =>
        this.watchHistoryService.saveProgress(save.id, {
          positionInSeconds: save.positionInSeconds,
          ended: save.ended,
        }).pipe(
          timeout(15000),
          catchError(error => {
            console.warn('Could not save progress:', error);

            if (this.activeId === save.id) {
              this.lastQueuedPosition = -1;
            }

            return EMPTY;
          }),
        ),
      ),
    ).subscribe();
  }

  get progress(): number {
    return this.duration > 0
      ? (this.currentTime / this.duration) * 100
      : 0;
  }

  ngAfterViewInit(): void {
    this.loadVideo();
  }

  ngOnChanges(): void {
    if (this.videoPlayer) {
      this.loadVideo();
    }
  }

  ngOnDestroy(): void {
    this.saveProgress();

    clearTimeout(this.controlsTimer);
    clearTimeout(this.seekTimer);
    clearInterval(this.progressTimer);

    this.progressRequest?.unsubscribe();

    this.activeId = null;
    this.videoPlayerService.destroy();

    // Finish queued saves without accepting new ones.
    this.saves.complete();
  }

  private loadVideo(): void {
    // Save the previous episode before changing the active ID.
    this.saveProgress();

    clearTimeout(this.controlsTimer);
    clearTimeout(this.seekTimer);
    clearInterval(this.progressTimer);

    this.progressRequest?.unsubscribe();

    this.activeId = null;
    this.videoPlayerService.destroy();

    this.currentTime = 0;
    this.duration = 0;
    this.isPaused = true;
    this.controlsVisible = true;
    this.qualityMenuOpen = false;

    this.hasPlayed = false;
    this.lastQueuedPosition = -1;

    const id = this.id;

    this.progressRequest = this.watchHistoryService
      .getProgress(id)
      .subscribe({
        next: progress => {
          this.activeId = id;
          console.log(progress)

          this.videoPlayerService.load(
            this.videoPlayer.nativeElement,
            id,
            progress.positionInSeconds,
          );
        },
        error: error => {
          console.warn('Could not load saved progress:', error);
        },
      });
  }

  private saveProgress(ended = false): void {
    const video = this.videoPlayer.nativeElement;

    if (
      this.activeId === null ||
      !this.hasPlayed ||
      video.seeking ||
      !Number.isFinite(video.currentTime)
    ) {
      return;
    }

    const position = Math.max(0, Math.floor(video.currentTime));

    if (!ended && position === this.lastQueuedPosition) {
      return;
    }

    this.lastQueuedPosition = position;

    this.saves.next({
      id: this.activeId,
      positionInSeconds: position,
      ended,
    });
  }

  onSeeked(): void {
    clearTimeout(this.seekTimer);

    this.seekTimer = setTimeout(() => {
      this.saveProgress();
    }, 2000);
  }

  onEnded(): void {
    clearTimeout(this.seekTimer);
    clearInterval(this.progressTimer);

    this.isPaused = true;
    this.saveProgress(true);
    this.showControls();
  }

  async togglePlayback(): Promise<void> {
    if (this.activeId === null) return;

    const video = this.videoPlayer.nativeElement;

    this.qualityMenuOpen = false;

    if (video.paused) {
      try {
        await video.play();
      } catch (error) {
        console.warn('Playback could not start:', error);
      }
    } else {
      video.pause();
    }

    this.showControls();
  }

  onPlay(): void {
    this.isPaused = false;
    this.hasPlayed = true;

    this.saveProgress();

    clearInterval(this.progressTimer);

    this.progressTimer = setInterval(() => {
      const video = this.videoPlayer.nativeElement;

      if (
        !video.paused &&
        !video.ended &&
        video.readyState >= HTMLMediaElement.HAVE_FUTURE_DATA
      ) {
        this.saveProgress();
      }
    }, 30000);

    this.showControls();
  }

  onPause(): void {
    this.isPaused = true;

    clearInterval(this.progressTimer);

    const video = this.videoPlayer.nativeElement;

    if (!video.ended && !video.seeking) {
      this.saveProgress();
    }

    this.showControls();
  }

  updateTime(): void {
    const video = this.videoPlayer.nativeElement;

    this.currentTime = video.currentTime;

    this.duration = Number.isFinite(video.duration)
      ? video.duration
      : 0;
  }

  seek(event: Event): void {
    const input = event.target as HTMLInputElement;

    this.seekTo(Number(input.value));
  }

  skip(seconds: number): void {
    this.seekTo(
      this.videoPlayer.nativeElement.currentTime + seconds,
    );
  }

  private seekTo(time: number): void {
    const video = this.videoPlayer.nativeElement;

    if (!Number.isFinite(video.duration)) {
      return;
    }

    // Cancel a pending seek save while the user seeks again.
    clearTimeout(this.seekTimer);

    video.currentTime = Math.max(
      0,
      Math.min(video.duration, time),
    );

    this.currentTime = video.currentTime;
    this.showControls();
  }

  updateVolume(): void {
    const video = this.videoPlayer.nativeElement;

    this.volume = video.volume;
    this.isMuted = video.muted || video.volume === 0;
  }

  toggleMute(): void {
    const video = this.videoPlayer.nativeElement;

    if (video.muted || video.volume === 0) {
      if (video.volume === 0) {
        video.volume = 0.5;
      }

      video.muted = false;
    } else {
      video.muted = true;
    }

    this.updateVolume();
    this.showControls();
  }

  setVolume(event: Event): void {
    const input = event.target as HTMLInputElement;
    const video = this.videoPlayer.nativeElement;

    video.volume = Number(input.value);
    video.muted = video.volume === 0;

    this.updateVolume();
    this.showControls();
  }

  selectQuality(index: number): void {
    this.videoPlayerService.setQuality(index);
    this.qualityMenuOpen = false;
    this.showControls();
  }

  onSettingsFocusOut(event: FocusEvent): void {
    const settings = event.currentTarget as HTMLElement;
    const nextElement = event.relatedTarget as Node | null;

    if (!nextElement || !settings.contains(nextElement)) {
      this.qualityMenuOpen = false;
      this.scheduleHideControls();
    }
  }

  showControls(): void {
    this.controlsVisible = true;
    this.scheduleHideControls();
  }

  scheduleHideControls(): void {
    clearTimeout(this.controlsTimer);

    if (this.isPaused || this.qualityMenuOpen) {
      return;
    }

    this.controlsTimer = setTimeout(() => {
      this.hideControls();
    }, 2500);
  }

  hideControls(): void {
    const focusedElement = document.activeElement;

    if (
      this.isPaused ||
      this.qualityMenuOpen ||
      this.playerControls.nativeElement.contains(focusedElement)
    ) {
      return;
    }

    clearTimeout(this.controlsTimer);
    this.controlsVisible = false;
  }

  async toggleFullscreen(): Promise<void> {
    const container = this.playerContainer.nativeElement;

    try {
      if (document.fullscreenElement === container) {
        await document.exitFullscreen();
      } else {
        await container.requestFullscreen();
      }
    } catch (error) {
      console.warn('Fullscreen could not be changed:', error);
    }
  }

  @HostListener('document:fullscreenchange')
  onFullscreenChange(): void {
    this.isFullscreen =
      document.fullscreenElement === this.playerContainer?.nativeElement;

    this.showControls();
  }

  formatTime(seconds: number): string {
    const total = Number.isFinite(seconds)
     ? Math.max(0, Math.floor(seconds))
      : 0;

    const hours = Math.floor(total / 3600);
    const minutes = Math.floor((total % 3600) / 60);
    const remainingSeconds = String(total % 60).padStart(2, '0');

    return hours > 0
      ? `${hours}:${String(minutes).padStart(2, '0')}:${remainingSeconds}`
      : `${minutes}:${remainingSeconds}`;
  }
}
