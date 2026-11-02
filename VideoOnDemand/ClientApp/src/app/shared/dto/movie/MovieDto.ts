import { HighlightType } from '../../enums/HighlightType';

export interface MovieDto {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
  releaseDate: string;
  highlight: HighlightType;
  genres: string[];
  durationInSeconds?: number;
  mediaAssetId : number;
}
