import { HighlightType } from "../enums/HighlightType";

export interface MovieUpdateDto{
    title:string;
    description:string;
    imageUrl:string;
    releaseDate:string;
    highLight: HighlightType;
    genreNames: string[];
}