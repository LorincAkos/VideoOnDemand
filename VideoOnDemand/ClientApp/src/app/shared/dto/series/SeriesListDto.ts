import { MediaFileStatus } from "../../enums/MediaFileStatus";

export interface SeriesListDto {
    id: number;
    title: string;
    releaseDate: Date;
    genres: string[];
    mediaFile: MediaFileStatus;
}