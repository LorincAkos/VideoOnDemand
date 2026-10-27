import { Component, ElementRef, HostListener, inject, OnInit, ViewChild } from '@angular/core';
import { VideoPlayerService } from '../../../../core/services/video-player.service';
import { ActivatedRoute, Router } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatSelectModule } from '@angular/material/select';
import { Subscription } from 'rxjs';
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
