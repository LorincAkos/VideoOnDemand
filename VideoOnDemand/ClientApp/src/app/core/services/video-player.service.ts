import { Injectable } from '@angular/core';
import Hls, { ErrorDetails } from 'hls.js';
import { Subject } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class VideoPlayerService {

  private hls?: Hls;
  private errorSubject = new Subject<string>();
  readonly error$ = this.errorSubject.asObservable();

  load(video: HTMLVideoElement, sourceId: number): void {
    this.destroy();
    const sourceUrl = `https://localhost:7193/api/Video/${encodeURIComponent(sourceId)}/master.m3u8`;

    if (Hls.isSupported()) {
      this.hls = new Hls();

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

  destroy(): void {
    if (this.hls) {
      this.hls.destroy();
      this.hls = undefined;
    }
  }
}
