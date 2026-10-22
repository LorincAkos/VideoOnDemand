export interface UploadSessionAddDto {
  fileName: string;
  fileSize: number;
  chunkSize: number;
  totalChunks: number;
  mediaAssetId: number;
}