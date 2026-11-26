import { HighlightType } from "../../enums/HighlightType";
import { SeasonDto } from "../season/SeasonDto";

export interface SeriesDto {
    id: number;
    title: string;
    description: string;
    imageUrl: string;
    releaseDate: string;
    highlight: HighlightType;
    genres: string[];
    seasons: SeasonDto[];
}