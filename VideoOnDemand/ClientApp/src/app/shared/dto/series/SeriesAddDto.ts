import { HighlightType } from "../../enums/HighlightType";
import { SeasonAddDto } from "../season/SeasonAddDto";

export interface SeriesAddDto {
    title: string;
    description: string;
    imageUrl: string;
    releaseDate: string;
    highlight: HighlightType;
    genreNames: string[];
    seasons: SeasonAddDto[];
}