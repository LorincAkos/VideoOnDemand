import { HighlightType } from "../../enums/HighlightType";

export class SeriesSearchDto {
    highlight: HighlightType = HighlightType.All;
        genres?: string[] = undefined;
}