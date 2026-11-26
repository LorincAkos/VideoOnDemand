import { HighlightType } from "../../enums/HighlightType";

export interface MovieUpdateDto {
    title: string;
    description: string;
    imageUrl: string;
    releaseDate: string;
    highlight: HighlightType;
    genreNames: string[];
}