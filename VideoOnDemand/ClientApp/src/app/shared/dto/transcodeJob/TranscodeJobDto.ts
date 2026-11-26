import { TranscodeStatus } from "../../enums/TranscodeStatus";

export interface TranscodeJobDto {
        id: number
        status: TranscodeStatus
        isForced: boolean
        createdAt: Date
        startedAt?: Date
        completedAt?: Date
        errorMessage?: string
}