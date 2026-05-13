import { Injectable } from '@angular/core';
import Hls from 'hls.js';

@Injectable({
  providedIn: 'root'
})
export class VideoPlayerService {

   private hls?: Hls;
   
   load(video: HTMLVideoElement, sourceId: number): void {
     this.destroy();
     const sourceUrl = `https://localhost:7193/api/Video/${encodeURIComponent(sourceId)}/master.m3u8`;
     
    if (Hls.isSupported()) {
      this.hls = new Hls();

      this.hls.loadSource(sourceUrl);
      this.hls.attachMedia(video);

      this.hls.on(Hls.Events.MANIFEST_PARSED, () => {
        video.play().catch(err => {
          console.warn('Autoplay failed:', err);
        });
      });
    } else if (video.canPlayType('application/vnd.apple.mpegurl')) {
      video.src = sourceUrl;

      video.addEventListener('loadedmetadata', () => {
        video.play().catch(err => {
          console.warn('Autoplay failed:', err);
        });
      });
    } else {
      console.error('HLS is not supported in this browser.');
    }
  }

  destroy(): void {
    if (this.hls) {
      this.hls.destroy();
      this.hls = undefined;
    }
  }
}
