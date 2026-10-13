import { HighlightType } from '../enums/HighlightType';

export interface MovieDto {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
  releaseDate: Date;
  highlight: HighlightType;
  genres: string[];
  durationINSeconds: number;
}
