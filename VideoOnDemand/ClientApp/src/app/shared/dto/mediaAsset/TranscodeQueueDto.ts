import { TitleType } from "../../enums/TitleType";
import { TranscodeQueueStatus } from "../../enums/TranscodeQueueStatus";

export interface TranscodeQueueDto {
    mediaAssetId: number;
    type:TitleType;
    jobId: number;
    isForced: boolean;
    status: TranscodeQueueStatus
}