import { Injectable, signal } from '@angular/core';
import Hls, { ErrorDetails } from 'hls.js';
import { Subject } from 'rxjs';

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
  private errorSubject = new Subject<string>();
  readonly error$ = this.errorSubject.asObservable();

  private readonly qualitiesState = signal<VideoQuality[]>([]);
  readonly qualities = this.qualitiesState.asReadonly();

  // -1 means automatic quality selection.
  private readonly selectedQualityState = signal(-1);
  readonly selectedQuality = this.selectedQualityState.asReadonly();

  load(video: HTMLVideoElement, sourceId: number): void {
    this.destroy();
    const sourceUrl = `https://localhost:7193/api/Video/${encodeURIComponent(sourceId)}/master.m3u8`;

    if (Hls.isSupported()) {
      this.hls = new Hls({
  xhrSetup: xhr => {
    xhr.withCredentials = true;
  },
});

      this.hls.on(Hls.Events.ERROR, (_, data) => {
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


      this.hls.on(Hls.Events.MANIFEST_PARSED, () => {
        const qualities = this.hls!.levels
          .map((level, index): VideoQuality => ({
            // Keep the original Hls.js index when sorting.
            index,
            height: level.height,
            label: level.height
              ? `${level.height}p`
              : `${Math.round(level.bitrate / 1000)} kbps`
          }))
          .sort((a, b) => b.height - a.height);

        this.qualitiesState.set(qualities);

        video.play().catch(err => {
          console.warn('Autoplay failed:', err);
        });
      });

      this.hls.loadSource(sourceUrl);
      this.hls.attachMedia(video);

    } else if (video.canPlayType('application/vnd.apple.mpegurl')) {

      video.src = sourceUrl;

      video.addEventListener('loadedmetadata', () => {
        video.play().catch(err => {
          console.warn('Autoplay failed:', err);
        });
      }, { once: true });

      video.addEventListener('error', () => {
        this.errorSubject.next('Video loading failed');
      }, { once: true });

    } else {
      this.errorSubject.next(
        'HLS is not supported in this browser'
      );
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
    if (this.hls) {
      this.hls.destroy();
      this.hls = undefined;
    }
  }
}
