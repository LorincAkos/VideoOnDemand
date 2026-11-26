import { PaginationDto } from "../common/PaginationDto";
export interface SeriesSearchDto extends PaginationDto {
    title: string;
    genreIds: number[];
}