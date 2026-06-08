export interface ProcessCardRequest {
  rawContent: string;
}

export interface ProcessCardResponse {
  success: boolean;
  markdownOutput: string;
}
