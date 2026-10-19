import { HighlightType } from "../../enums/HighlightType";

export class MovieSearchDto{
    highlight: HighlightType = HighlightType.All;
    genres?: string[] = undefined;
}