import { WatchState } from "../../enums/WatchState";
import { PaginationDto } from "../common/PaginationDto";

export interface WatchListSearchDto extends PaginationDto {
  state: WatchState;
}