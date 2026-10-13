import { HighlightType } from "../enums/HighlightType";
import { SeasonAddDto } from "./SeasonAddDto";

export interface SeriesAddDto{
    title:string;
    description:string;
    imageUrl:string;
    releaseDate:string;
    highLight: HighlightType;
    genreNames: string[];
    seasons: SeasonAddDto[];
}