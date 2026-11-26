import { HighlightType } from '../../enums/HighlightType';
import { MediaAssetStatus } from '../../enums/MediaAssetStatus';

export interface MovieDto {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
  releaseDate: string;
  highlight: HighlightType;
  genres: string[];
  durationInSeconds?: number;
  
  mediaAssetId: number;
  mediaAssetStatus: MediaAssetStatus;
}
