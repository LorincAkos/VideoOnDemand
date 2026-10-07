import { Component, inject } from '@angular/core';
import { ReactiveFormsModule, FormBuilder, Validators, FormGroup, FormArray } from '@angular/forms';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { SeriesAddDto } from '../../../../shared/dto/SeriesAddDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { HttpService } from '../../../../core/services/http.service';

@Component({
  selector: 'app-media-creator',
  imports: [ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule],
  templateUrl: './media-creator.component.html',
  styleUrl: './media-creator.component.scss'
})
export class MediaCreatorComponent {
  private fb = inject(FormBuilder);
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType)
    .filter(value => typeof value === 'number');

  seriesForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['', Validators.required],
    release: [new Date(), Validators.required],
    highLightType: [HighlightType.None, Validators.required],
    genres: this.fb.array<string>([]),
    seasons: this.fb.array<FormGroup>([])
  });

  constructor(
    private readonly httpService: HttpService) {
  }

  get seasons(): FormArray {
    return this.seriesForm.controls.seasons;
  }

  get genres(): FormArray {
    return this.seriesForm.controls.genres;
  }

  createSeason(): FormGroup {
    return this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      seasonNumber: [this.seasons.length + 1, Validators.required],
      episodes: this.fb.array<FormGroup>([])
    });
  }

  createEpisode(episodeNumber: number): FormGroup {
    return this.fb.group({
      title: ['', Validators.required],
      episodeNumber: [episodeNumber, Validators.required],
      description: ['', Validators.required],
      durationInSeconds: [0, [
        Validators.required,
        Validators.min(1)
      ]]
    });
  }

  addSeason(): void {
    this.seasons.push(this.createSeason());
  }

  removeSeason(index: number): void {
    this.seasons.removeAt(index);
  }

  getEpisodes(seasonIndex: number): FormArray {
    return this.seasons
      .at(seasonIndex)
      .get('episodes') as FormArray;
  }

  addEpisode(seasonIndex: number): void {
    const episodes = this.getEpisodes(seasonIndex);

    episodes.push(
      this.createEpisode(episodes.length + 1)
    );
  }

  removeEpisode(seasonIndex: number, episodeIndex: number): void {
    this.getEpisodes(seasonIndex).removeAt(episodeIndex);
  }

  addGenre(value: string): void {
    const genre = value.trim();

    if (!genre) {
      return;
    }

    this.genres.push(
      this.fb.control(genre)
    );
  }

  removeGenre(index: number): void {
    this.genres.removeAt(index);
  }

  submit(): void {
    if (this.seriesForm.invalid) {
      this.seriesForm.markAllAsTouched();
      return;
    }

    const dto = this.seriesForm.getRawValue() as SeriesAddDto;

    console.log(dto);
    this.httpService.addSeries(dto);
    // this.seriesService.add(dto).subscribe(...);
  }
}
