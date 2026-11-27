import { Component, inject, OnInit } from '@angular/core';
import {
  FormBuilder,
  Validators,
  FormArray,
  ReactiveFormsModule,
} from '@angular/forms';
import { ActivatedRoute, Router } from '@angular/router';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { toDate } from '../../../../shared/utils/utils';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { SeasonDto } from '../../../../shared/dto/season/SeasonDto';
import { EpisodeDto } from '../../../../shared/dto/episode/EpisodeDto';
import { Observable, concatMap, forkJoin, of } from 'rxjs';
import {
  EpisodeForm,
  EpisodeFormValue,
  SeasonForm,
  SeasonFormValue,
  SeriesForm,
} from './series-form.types';
import {
  episodeFormToEpisodeAddDto,
  episodeFormToEpisodeUpdateDto,
  seasonFormToSeasonAddDto,
  seasonFormToSeasonUpdateDto,
  seriesFormtoSeriesAddDto,
  seriesFormToSeriesUpdateDto,
} from './series-form.utils';
import { GenreService } from '../../../../core/api/genre.service';
import { SeriesService } from '../../../../core/api/series.service';
import { NotificationService } from '../../../../core/services/notification.service';

@Component({
  selector: 'app-series-editor',
  imports: [
    ReactiveFormsModule,
    MatFormFieldModule,
    MatInputModule,
    MatButtonModule,
    MatIconModule,
    MatCardModule,
    MatSelectModule,
    MatDatepickerModule,
    MatNativeDateModule,
  ],
  templateUrl: './series-editor.component.html',
  styleUrl: './series-editor.component.scss',
})
export class SeriesEditorComponent implements OnInit {
  private fb = inject(FormBuilder);
  private readonly genreService = inject(GenreService);
  private readonly seriesService = inject(SeriesService);
  private readonly notificationService = inject(NotificationService);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);

  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType).filter(
    (value) => typeof value === 'number',
  );

  genreList: GenreDto[] = [];

  seriesId: number | undefined = undefined;
  series: SeriesDto | undefined = undefined;

  seriesForm: SeriesForm = this.fb.nonNullable.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: [''],
    releaseDate: [new Date(), Validators.required],
    highlight: [HighlightType.None, Validators.required],
    genreNames: this.fb.nonNullable.control<string[]>([]),
    seasons: this.fb.array<SeasonForm>([]),
  });

  ngOnInit(): void {
    this.genreService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    });

    const seriesIdParam = this.route.snapshot.paramMap.get('id');
    if (seriesIdParam === null) {
      return;
    }
    this.seriesId = Number(seriesIdParam);

    this.seriesService.getSeriesById(this.seriesId).subscribe({
      next: (series) => {
        this.series = series;
        this.formSetter();
      },
    });
  }

  get seasons(): FormArray<SeasonForm> {
    return this.seriesForm.controls.seasons;
  }

  formSetter() {
    if (this.series) {
      this.seriesForm.patchValue({
        title: this.series.title,
        description: this.series.description,
        imageUrl: this.series.imageUrl,
        releaseDate: toDate(this.series.releaseDate),
        highlight: this.series.highlight,
        genreNames: this.series.genres,
      });

      this.seasons.clear();

      for (const season of this.series.seasons) {
        this.seasons.push(this.createSeason(season));
      }

      this.seriesForm.markAsPristine();
    }
  }

  createSeason(season?: SeasonDto, seasonNumber?: number): SeasonForm {
    return this.fb.nonNullable.group({
      id: this.fb.control<number | null>(season?.id ?? null),
      seasonNumber: [
        season?.seasonNumber ?? seasonNumber ?? 1,
        [Validators.required, Validators.min(1)],
      ],
      title: [season?.title ?? '', Validators.required],
      description: [season?.description ?? ''],
      episodes: this.fb.array<EpisodeForm>(
        season?.episodes.map((e) => this.createEpisode(e)) ?? [],
      ),
    });
  }

  createEpisode(episode?: EpisodeDto, episodeNumber?: number): EpisodeForm {
    return this.fb.nonNullable.group({
      id: this.fb.control<number | null>(episode?.id ?? null),
      episodeNumber: [
        episode?.episodeNumber ?? episodeNumber ?? 1,
        [Validators.required, Validators.min(1)],
      ],
      title: [episode?.title ?? '', Validators.required],
      description: [episode?.description ?? ''],
    });
  }

  addSeason(): void {
    this.seasons.push(this.createSeason(undefined, this.seasons.length + 1));
  }

  removeSeason(index: number): void {
    this.seasons.removeAt(index);
  }

  getEpisodes(seasonIndex: number): FormArray<EpisodeForm> {
    return this.seasons.at(seasonIndex).get('episodes') as FormArray<EpisodeForm>;
  }

  addEpisode(seasonIndex: number): void {
    const episodes = this.getEpisodes(seasonIndex);

    episodes.push(this.createEpisode(undefined, episodes.length + 1));
  }

  removeEpisode(seasonIndex: number, episodeIndex: number): void {
    this.getEpisodes(seasonIndex).removeAt(episodeIndex);
  }

  private genreCompare(a: string[], b: string[]): boolean {
    return (
      a.length === b.length &&
      [...a].sort().every((genre, index) => genre === [...b].sort()[index])
    );
  }

  isSeriesDataModified(): boolean {
    const form = this.seriesForm.getRawValue();
    if (!this.series) return false;
    return (
      form.title !== this.series.title ||
      form.description !== this.series.description ||
      form.imageUrl !== this.series.imageUrl ||
      form.releaseDate?.getTime() !==
      toDate(this.series.releaseDate).getTime() ||
      form.highlight !== this.series.highlight ||
      !this.genreCompare(form.genreNames, this.series.genres)
    );
  }

  isSeasonModified(form: SeasonFormValue): boolean {
    if (form.id === null) return false;
    const original = this.series!.seasons.find((s) => s.id === form.id);

    if (!original) return false;

    return (
      form.seasonNumber !== original.seasonNumber ||
      form.title !== original.title ||
      form.description !== original.description
    );
  }

  isEpisodeModified(
    form: EpisodeFormValue,
    episodeList: Map<number, EpisodeDto>,
  ): boolean {
    if (form.id === null) return false;

    const original = episodeList.get(form.id);

    if (!original) return false;

    return (
      form.title !== original.title ||
      form.description !== original.description ||
      form.episodeNumber !== original.episodeNumber
    );
  }

  submit(): void {
    if (this.seriesForm.invalid) {
      this.seriesForm.markAllAsTouched();
      this.notificationService.show('A required field is missing or incorrect.', 'error');
      return;
    }

    if (!this.series) {
      const dto = seriesFormtoSeriesAddDto(this.seriesForm.getRawValue());

      this.seriesService.addSeries(dto).subscribe({
        next: () => {
          this.notificationService.show('Series added successfully.', 'success');
          this.router.navigate(["/dashboard/series-list"]);
        },
        error: (err) => {
          this.notificationService.show('Failed to add series.', 'error');
        },
      });
      return;
    }

    //NOTE: Updateing the series by checking changes bettween the form and the original series data
    const updateRequests: Observable<unknown>[] = [];
    const addRequests: Observable<unknown>[] = [];
    const deleteRequests: Observable<unknown>[] = [];

    const execute = (requests: Observable<unknown>[]) =>
      requests.length > 0 ? forkJoin(requests) : of([]);

    //Check for modified series data
    if (this.isSeriesDataModified()) {
      updateRequests.push(this.seriesService.updateSeries(this.seriesId!, seriesFormToSeriesUpdateDto(this.seriesForm.getRawValue())))
    }

    //Filter for modified seasons then update: make formValue.seasons to SeasonUpdateDto and filter for null ids, since the update dto has ids
    const seasonForms = this.seriesForm.controls.seasons.getRawValue();
    seasonForms
      .filter((s) => s.id !== null && this.isSeasonModified(s))
      .forEach((s) => {
        updateRequests.push(
          this.seriesService.updateSeason(s.id!, seasonFormToSeasonUpdateDto(s)),
        );
      });

    //Filter for newly added seasons then add
    seasonForms
      .filter((s) => s.id === null)
      .forEach((s) =>
        addRequests.push(
          this.seriesService.addSeason(
            this.seriesId!,
            seasonFormToSeasonAddDto(s),
          ),
        ),
      );

    //Filter for modified episodes then update
    const originalEpisodes = new Map(
      this.series!.seasons.flatMap((s) => s.episodes).map(
        (e) => [e.id, e] as const,
      ),
    );

    seasonForms
      .filter((s) => s !== null)
      .flatMap((s) => s.episodes)
      .filter(
        (e) => e.id !== null && this.isEpisodeModified(e, originalEpisodes),
      )
      .forEach((e) =>
        updateRequests.push(
          this.seriesService.updateEpisode(
            e.id!,
            episodeFormToEpisodeUpdateDto(e),
          ),
        ),
      );

    //Filter for newly added episodes then add
    seasonForms
      .filter((s) => s.id !== null)
      .forEach((s) => {
        s.episodes
          .filter((e) => e.id === null)
          .forEach((e) =>
            addRequests.push(
              this.seriesService.addEpisode(s.id!, episodeFormToEpisodeAddDto(e)),
            ),
          );
      });

    //Filter for deleted seasons and episodes
    const seasonFormsById = new Map(
      seasonForms
        .filter((season) => season.id !== null)
        .map((season) => [season.id, season] as const),
    );

    for (const originalSeason of this.series.seasons) {
      const currentSeason = seasonFormsById.get(originalSeason.id);

      if (!currentSeason) {
        deleteRequests.push(
          this.seriesService.deleteSeason(originalSeason.id),
        );
        continue;
      }

      const currentEpisodeIds = new Set(
        currentSeason.episodes.map((episode) => episode.id),
      );

      for (const originalEpisode of originalSeason.episodes) {
        if (!currentEpisodeIds.has(originalEpisode.id)) {
          deleteRequests.push(
            this.seriesService.deleteEpisode(originalEpisode.id),
          );
        }
      }
    }

    //Api call
    execute(deleteRequests)
      .pipe(
        concatMap(() => execute(updateRequests)),
        concatMap(() => execute(addRequests)),
      )
      .subscribe({
        next: () => {
          this.notificationService.show('Series updated successfully.', 'success');
          this.router.navigate(["/dashboard/series-list"]);
        },
        error: (err) => {
          this.notificationService.show('Failed to update series.', 'error');
        }
      });
  }

  back() {
    this.router.navigate(["/dashboard/series-list"]);
  }
}
