import { HighlightType } from "../enums/HighlightType";
import { SeasonDto } from "./SeasonDto";

export interface SeriesDto{
    id:number;
    title:string;
    description:string;
    imageUrl:string;
    release:Date;
    highLightType: HighlightType;
    genres: string[];
    seasons: SeasonDto[];
}