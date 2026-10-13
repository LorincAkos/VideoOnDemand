import { Component, inject, OnInit } from '@angular/core';
import { FormBuilder, Validators, FormGroup, FormArray, ReactiveFormsModule } from '@angular/forms';
import { HttpService } from '../../../../core/services/http.service';
import { SeriesAddDto } from '../../../../shared/dto/SeriesAddDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { GenreDto } from '../../../../shared/dto/GenreDto';
import { formatDate } from '../../../../shared/utils/utils';

@Component({
  selector: 'app-series-creator',
  imports: [ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule],
  templateUrl: './series-creator.component.html',
  styleUrl: './series-creator.component.scss'
})
export class SeriesCreatorComponent implements OnInit{
  private fb = inject(FormBuilder);
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType)
    .filter(value => typeof value === 'number');

  genreList: GenreDto[] = []

  seriesForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['', Validators.required],
    releaseDate: [new Date(), Validators.required],
    highLight: [HighlightType.None, Validators.required],
    genreNames: this.fb.control<string[]>([]),
    seasons: this.fb.array<FormGroup>([])
  });

  constructor(
    private readonly httpService: HttpService) {
  }
  ngOnInit(): void {
    this.httpService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    })
  }

  get seasons(): FormArray {
    return this.seriesForm.controls.seasons;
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

  submit(): void {
    if (this.seriesForm.invalid) {
      this.seriesForm.markAllAsTouched();
      return;
    }

    const formValue = this.seriesForm.getRawValue();
    const dto = { ...formValue, releaseDate: formatDate(formValue.releaseDate!) } as SeriesAddDto;

    console.log(dto);
    this.httpService.addSeries(dto);
    // this.seriesService.add(dto).subscribe(...);
  }
}
