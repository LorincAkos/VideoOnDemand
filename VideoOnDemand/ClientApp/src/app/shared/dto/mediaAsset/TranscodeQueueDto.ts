import { TranscodeQueueStatus } from "../../enums/TranscodeQueueStatus";

export interface TranscodeQueueDto {
    mediaAssetId: number;
    jobId: number;
    isForced: boolean;
    status: TranscodeQueueStatus
}