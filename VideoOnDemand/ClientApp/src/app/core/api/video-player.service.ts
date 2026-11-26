import { Injectable, signal } from '@angular/core';
import Hls, { ErrorDetails } from 'hls.js';
import { Subject } from 'rxjs';
import { environment } from '../../../environments/environment';

export interface VideoQuality {
  index: number;
  height: number;
  label: string;
}
@Injectable({
  providedIn: 'root'
})
export class VideoPlayerService {
  private hls?: Hls;
  private video?: HTMLVideoElement;
  private videoEvents?: AbortController;

  private readonly errorSubject = new Subject<string>();
  readonly error$ = this.errorSubject.asObservable();

  private readonly qualitiesState = signal<VideoQuality[]>([]);
  readonly qualities = this.qualitiesState.asReadonly();

  private readonly selectedQualityState = signal(-1);
  readonly selectedQuality = this.selectedQualityState.asReadonly();

  load(
    video: HTMLVideoElement,
    sourceId: number,
    startPosition: number = 0,
  ): void {
    this.destroy();

    this.video = video;
    this.videoEvents = new AbortController();

    const sourceUrl = `${environment.apiUrl}/Video/${sourceId}/master.m3u8`;

    const position = Math.max(0, Math.floor(startPosition));

    video.crossOrigin = 'use-credentials';

    video.addEventListener('loadedmetadata', () => {
      if (
        position > 0 &&
        Number.isFinite(video.duration) &&
        position < video.duration
      ) {
        video.currentTime = position;
      }

      video.play().catch(error => {
        console.warn('Autoplay failed:', error);
      });
    }, {
      once: true,
      signal: this.videoEvents.signal,
    });

    if (Hls.isSupported()) {
      const hls = new Hls({
        startPosition: position,

        xhrSetup: xhr => {
          xhr.withCredentials = true;
        },
      });

      this.hls = hls;

      hls.on(Hls.Events.ERROR, (_, data) => {
        if (
          data.details === ErrorDetails.MANIFEST_LOAD_ERROR &&
          data.response?.code === 404
        ) {
          this.errorSubject.next('Video not found');
          this.destroy();
          return;
        }

        if (data.fatal) {
          this.errorSubject.next('Video playback failed');
          this.destroy();
        }
      });

      hls.on(Hls.Events.MANIFEST_PARSED, () => {
        const qualities = hls.levels
          .map((level, index): VideoQuality => ({
            index,
            height: level.height,

            label: level.height
              ? `${level.height}p`
              : `${Math.round(level.bitrate / 1000)} kbps`,
          }))
          .sort((a, b) => b.height - a.height);

        this.qualitiesState.set(qualities);
      });

      hls.loadSource(sourceUrl);
      hls.attachMedia(video);
    } else if (
      video.canPlayType('application/vnd.apple.mpegurl')
    ) {
      video.addEventListener('error', () => {
        this.errorSubject.next('Video loading failed');
        this.destroy();
      }, {
        once: true,
        signal: this.videoEvents.signal,
      });

      video.src = sourceUrl;
      video.load();
    } else {
      this.errorSubject.next(
        'HLS is not supported in this browser',
      );

      this.destroy();
    }
  }

  setQuality(index: number): void {
    const hls = this.hls;

    if (
      !hls ||
      !Number.isInteger(index) ||
      index < -1 ||
      index >= hls.levels.length
    ) {
      return;
    }

    hls.nextLevel = index;
    this.selectedQualityState.set(index);
  }

  destroy(): void {
    this.videoEvents?.abort();
    this.videoEvents = undefined;

    const video = this.video;
    this.video = undefined;

    this.hls?.destroy();
    this.hls = undefined;

    if (video) {
      video.pause();
      video.removeAttribute('src');
      video.load();
    }

    this.qualitiesState.set([]);
    this.selectedQualityState.set(-1);
  }
}
