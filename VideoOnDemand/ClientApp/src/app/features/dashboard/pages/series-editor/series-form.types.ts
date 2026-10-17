import { FormGroup, FormControl, FormArray } from "@angular/forms";
import { HighlightType } from "../../../../shared/enums/HighlightType";

export type SeriesFormValue = ReturnType<SeriesForm['getRawValue']>;
export type SeasonFormValue = ReturnType<SeasonForm['getRawValue']>;
export type EpisodeFormValue = ReturnType<EpisodeForm['getRawValue']>;

export type SeriesForm = FormGroup<{
  title: FormControl<string>;
  description: FormControl<string>;
  imageUrl: FormControl<string>;
  releaseDate: FormControl<Date>;
  highlight: FormControl<HighlightType>;
  genreNames: FormControl<string[]>;
  seasons: FormArray<SeasonForm>;
}>;

export type SeasonForm = FormGroup<{
  id: FormControl<number | null>;
  seasonNumber: FormControl<number>;
  title: FormControl<string>;
  description: FormControl<string>;
  episodes: FormArray<EpisodeForm>;
}>;

export type EpisodeForm = FormGroup<{
  id: FormControl<number | null>;
  episodeNumber: FormControl<number>;
  title: FormControl<string>;
  description: FormControl<string>;
  durationInSeconds: FormControl<number>;
}>;