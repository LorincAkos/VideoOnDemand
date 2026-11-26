import { PaginationDto } from "../common/PaginationDto";

export interface MovieSearchDto extends PaginationDto {
    title: string;
    genreIds: number[];
}