import { MediaFileStatus } from "../../enums/MediaFileStatus";

export interface MovieListDto {
  id: number;
  title: string;
  releaseDate: string;
  genres: string[];
  mediaAssetId: number;
  mediaFile: MediaFileStatus;
}