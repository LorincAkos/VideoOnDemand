import { TitleType } from "../../enums/TitleType";

export interface WatchListItemDto {
  id: number;
  type: TitleType;
  title: string;
  imageUrl: string;
  releaseDate: string
}