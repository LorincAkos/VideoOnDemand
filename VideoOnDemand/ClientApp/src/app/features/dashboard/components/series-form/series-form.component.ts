import { Component, inject } from '@angular/core';
import {
  FormBuilder,
  Validators,
  FormGroup,
  ReactiveFormsModule,
  FormArray,
} from '@angular/forms';
import { HttpService } from '../../../../core/services/http.service';
import { GenreDto } from '../../../../shared/dto/genre/GenreDto';
import { HighlightType } from '../../../../shared/enums/HighlightType';
import { MatButtonModule } from '@angular/material/button';
import { MatCardModule } from '@angular/material/card';
import { MatNativeDateModule } from '@angular/material/core';
import { MatDatepickerModule } from '@angular/material/datepicker';
import { MatFormFieldModule } from '@angular/material/form-field';
import { MatIconModule } from '@angular/material/icon';
import { MatInputModule } from '@angular/material/input';
import { MatSelectModule } from '@angular/material/select';
import { SeriesAddDto } from '../../../../shared/dto/SeriesAddDto';
import { formatDate } from '../../../../shared/utils/utils';
import { SeriesDto } from '../../../../shared/dto/series/SeriesDto';
import { ActivatedRoute } from '@angular/router';
import { SeasonFormComponent } from '../season-form/season-form.component';

@Component({
  selector: 'app-series-form',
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
    SeasonFormComponent,
  ],
  templateUrl: './series-form.component.html',
  styleUrl: './series-form.component.scss',
})
export class SeriesFormComponent {
  private fb = inject(FormBuilder);
  readonly HighlightType = HighlightType;
  highlightTypes = Object.values(HighlightType).filter(
    (value) => typeof value === 'number',
  );

  genreList: GenreDto[] = [];
  seriesId: number | undefined = undefined;
  series: SeriesDto | undefined = undefined;

  seriesForm = this.fb.group({
    title: ['', Validators.required],
    description: ['', Validators.required],
    imageUrl: ['', Validators.required],
    releaseDate: [new Date(), Validators.required],
    highlight: [HighlightType.None, Validators.required],
    genreNames: this.fb.control<string[]>([]),
    seasons: this.fb.array<FormGroup>([]),
  });

  constructor(
    private readonly httpService: HttpService,
    private readonly route: ActivatedRoute,
  ) {}
  ngOnInit(): void {
    this.httpService.getGenreRange().subscribe({
      next: (genres) => {
        this.genreList = genres;
      },
    });

    this.route.queryParamMap.subscribe((params) => {
      this.seriesId = Number(params.get('id'));
    });
    if (!this.seriesId) {
      return;
    }

    this.httpService.getSeriesById(this.seriesId).subscribe({
      next: (series) => {
        this.series = series;
        this.formSetter();
      },
    });
  }

  get seasons(): FormArray {
    return this.seriesForm.controls.seasons;
  }

  formSetter() {}

  addSeason(): void {
    this.seasons.push(this.createSeason());
  }

  createSeason(): FormGroup {
    return this.fb.group({
      title: ['', Validators.required],
      description: ['', Validators.required],
      seasonNumber: [this.seasons.length + 1, Validators.required],
      episodes: this.fb.array<FormGroup>([]),
    });
  }

  submit(): void {
    if (this.seriesForm.invalid) {
      this.seriesForm.markAllAsTouched();
      return;
    }

    const formValue = this.seriesForm.getRawValue();
    const dto = {
      ...formValue,
      releaseDate: formatDate(formValue.releaseDate!),
    } as SeriesAddDto;

    if (this.series) {
      return;
    }
    console.log(dto);
    this.httpService.addSeries(dto);
  }
}
