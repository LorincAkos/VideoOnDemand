export interface UploadProgressDto {
  uploadId: number;
  uploadedChunks: number;
  totalChunks: number;
  percentage: number;
  status: 'uploading' | 'processing' | 'completed';

  message?: string;
  transcodingQueued?: boolean;
}
