import { HighlightType } from "../enums/HighlightType";

export interface MovieAddDto{
    title:string;
    description:string;
    imageUrl:string;
    releaseDate:string;
    highLight: HighlightType;
    genreNames: string[];
}