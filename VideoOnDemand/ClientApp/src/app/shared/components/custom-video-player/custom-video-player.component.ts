import { AfterViewInit, Component, ElementRef, HostListener, inject, Input, OnChanges, OnDestroy, ViewChild } from '@angular/core';
import { VideoPlayerService } from '../../../core/services/video-player.service';
import { AsyncPipe } from '@angular/common';

@Component({
  selector: 'app-custom-video-player',
  imports: [AsyncPipe],
  templateUrl: './custom-video-player.component.html',
  styleUrl: './custom-video-player.component.scss'
})
export class CustomVideoPlayerComponent implements AfterViewInit, OnChanges, OnDestroy{
  @Input({ required: true }) id!: number;

  @ViewChild('videoPlayer')
  videoPlayer!: ElementRef<HTMLVideoElement>;

  @ViewChild('playerContainer')
  playerContainer!: ElementRef<HTMLDivElement>;

  @ViewChild('playerControls')
  playerControls!: ElementRef<HTMLDivElement>;

  readonly videoPlayerService = inject(VideoPlayerService);

  isPaused = true;
  isMuted = false;
  volume = 1;

  currentTime = 0;
  duration = 0;

  isFullscreen = false;
  controlsVisible = true;
  qualityMenuOpen = false;

  private controlsTimer?: ReturnType<typeof setTimeout>;

  get progress(): number {
    return this.duration > 0
      ? (this.currentTime / this.duration) * 100
      : 0;
  }

  ngAfterViewInit(): void {
    this.loadVideo();
  }

  ngOnChanges(): void {
    // The view exists when the input changes after initialization.
    if (this.videoPlayer) {
      this.loadVideo();
    }
  }

  ngOnDestroy(): void {
    clearTimeout(this.controlsTimer);
    this.videoPlayerService.destroy();
  }

  private loadVideo(): void {
    clearTimeout(this.controlsTimer);

    this.currentTime = 0;
    this.duration = 0;
    this.isPaused = true;
    this.controlsVisible = true;
    this.qualityMenuOpen = false;

    this.videoPlayerService.load(
      this.videoPlayer.nativeElement,
      this.id
    );
  }

  async togglePlayback(): Promise<void> {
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
    this.showControls();
  }

  onPause(): void {
    this.isPaused = true;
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
      this.videoPlayer.nativeElement.currentTime + seconds
    );
  }

  private seekTo(time: number): void {
    const video = this.videoPlayer.nativeElement;

    if (!Number.isFinite(video.duration)) {
      return;
    }

    video.currentTime = Math.max(
      0,
      Math.min(video.duration, time)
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
