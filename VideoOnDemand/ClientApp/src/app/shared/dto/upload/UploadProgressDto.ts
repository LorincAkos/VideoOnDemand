export interface UploadProgressDto {
  uploadId: number;
  uploadedChunks: number;
  totalChunks: number;
  percentage: number;
  status: 'uploading' | 'processing' | 'completed';

  //For completion handling
  message?: string;
  transcodingQueued?: boolean;
}