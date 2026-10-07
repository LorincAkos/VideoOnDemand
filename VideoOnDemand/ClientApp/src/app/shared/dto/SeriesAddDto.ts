import { HighlightType } from "../enums/HighlightType";
import { SeasonAddDto } from "./SeasonAddDto";

export interface SeriesAddDto{
    title:string;
    description:string;
    imageUrl:string;
    release:Date;
    highLightType: HighlightType;
    genres: string[];
    seasons: SeasonAddDto[];
}