import { MediaAssetStatus } from "../../enums/MediaAssetStatus"
import { TitleType } from "../../enums/TitleType"

export interface MediaAssetListDto {
    id: number
    title: string
    type: TitleType
    status: MediaAssetStatus
    logCount: number
}