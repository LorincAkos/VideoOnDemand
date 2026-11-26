import { HighlightType } from "../../enums/HighlightType";

export interface SeriesUpdateDto {
        title: string;
        description: string;
        imageUrl: string;
        releaseDate: string;
        highlight: HighlightType;
        genreNames: string[];
}