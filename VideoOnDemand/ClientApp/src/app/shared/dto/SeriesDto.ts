import { HighlightType } from "../enums/HighlightType";
import { SeasonDto } from "./SeasonDto";

export interface SeriesDto{
    id:number;
    title:string;
    description:string;
    imageUrl:string;
    releaseDate:Date;
    highlight: HighlightType;
    genres: string[];
    seasons: SeasonDto[];
}