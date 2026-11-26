import { TitleType } from "../../enums/TitleType";
import { TranscodeQueueStatus } from "../../enums/TranscodeQueueStatus";

export interface TranscodeQueueDto {
    mediaAssetId: number;
    jobId: number;
    title: string;
    type: TitleType;
    isForced: boolean;
    status: TranscodeQueueStatus
}