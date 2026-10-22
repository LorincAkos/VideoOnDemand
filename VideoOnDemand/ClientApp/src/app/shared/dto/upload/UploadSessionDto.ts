export interface UploadSessionDto {
  uploadId: string;
  fileName: string;
  fileSize: number;
  chunkSize: number;
  uploadedChunks: number[];
  totalChunks: number;
  status: 'Uploading' | 'Completed' | 'Failed';
}