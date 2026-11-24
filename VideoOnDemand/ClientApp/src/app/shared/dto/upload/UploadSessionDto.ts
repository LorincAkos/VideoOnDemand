export interface UploadSessionDto {
  uploadId: number;
  fileName: string;
  fileSize: number;
  chunkSize: number;
  uploadedChunks: number[];
  totalChunks: number;
  status: 'Uploading' | 'Completed' | 'Failed';
}