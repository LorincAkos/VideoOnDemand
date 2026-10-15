import { Component, inject } from '@angular/core';
import { FormBuilder, Validators, FormGroup, FormArray, ReactiveFormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { SeriesAddDto } from '../../../../shared/dto/SeriesAddDto';
import { SeriesDto } from '../../../../shared/dto/SeriesDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { HttpService } from '../../../../core/services/http.service';
import { formatDate, toDate } from '../../../../shared/utils/utils';
import { GenreDto } from '../../../../shared/dto/GenreDto';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { SeasonDto } from '../../../../shared/dto/SeasonDto';
import { EpisodeDto } from '../../../../shared/dto/EpisodeDto';

@Component({
  selector: 'app-series-editor',
  imports: [ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule],
  templateUrl: './series-editor.component.html',
  styleUrl: './series-editor.component.scss'
})
export class SeriesEditorComponent {
  private fb = inject(FormBuilder);
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType)
    .filter(value => typeof value === 'number');

  genreList: GenreDto[] = []

  seriesId: number | undefined = undefined;
  series: SeriesDto | undefined = undefined;

  seriesForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['', Validators.required],
    releaseDate: [new Date(), Validators.required],
    highlight: [HighlightType.None, Validators.required],
    genreNames: this.fb.control<string[]>([]),
    seasons: this.fb.array<FormGroup>([])
  });

  constructor(
    private readonly httpService: HttpService,
    private readonly route: ActivatedRoute,) {
  }
  ngOnInit(): void {
    this.httpService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    })

    this.seriesId = Number(this.route.snapshot.paramMap.get('id'))
    if (!this.seriesId) {
      return;
    }

    this.httpService.getSeriesById(this.seriesId).subscribe({
      next: (series) => {
        this.series = series;
        console.log(series)
        this.formSetter();
      }
    })
  }

  get seasons(): FormArray {
    return this.seriesForm.controls.seasons;
  }

  formSetter() {
    if (this.series) {
      console.log(this.series.releaseDate)
      this.seriesForm.patchValue({
        title: this.series.title,
        description: this.series.description,
        imageUrl: this.series.imageUrl,
        releaseDate: toDate(this.series.releaseDate),
        highlight: this.series.highlight,
        genreNames: this.series.genres
      });

      this.seasons.clear();

      for (const season of this.series.seasons) {
        this.seasons.push(this.createSeason(season));
      }

      this.seriesForm.markAsPristine();
    }
  }

  createSeason(season?: SeasonDto, seasonNumber?: number): FormGroup {
    return this.fb.group({
      id: [season?.id ?? null as number | null],
      seasonNumber: [
        season?.seasonNumber ?? seasonNumber,
        [Validators.required, Validators.min(1)]
      ],
      title: [season?.title ?? '', Validators.required],
      description: [season?.description ?? ''],
      episodes: this.fb.array<FormGroup>(
        season?.episodes.map(e => this.createEpisode(e)) ?? [])
    });
  }

  createEpisode(episode?: EpisodeDto, episodeNumber?: number): FormGroup {
    return this.fb.group({
      id: [episode?.id ?? null as number | null],
      episodeNumber: [
        episode?.episodeNumber ?? episodeNumber,
        [Validators.required, Validators.min(1)]
      ],
      title: [episode?.title ?? '', Validators.required],
      description: [episode?.description ?? ''],
      durationInSeconds: [
        episode?.durationInSeconds ?? 0,
        [Validators.required, Validators.min(1)]
      ]
    });
  }

  addSeason(): void {
    this.seasons.push(this.createSeason(undefined, this.seasons.length + 1));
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
      this.createEpisode(undefined, episodes.length + 1)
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

    if (!this.series) {
      this.httpService.addSeries(dto).subscribe({
        next: () => {
          console.log("Successful add")
        },
        error: (err) => {
          console.error('Failed to add series:', err);
        }
      });;
      return;
    }

    //Check for modified series data

    //Filter for modified seasons then update: make formValue.seasons to SeasonUpdateDto and filter for null ids, since the update dto has ids

    //Filter for newly added seasons then add

    //Filter for modified episodes then update

    //Filter for newly added episodes then add
  }
}
