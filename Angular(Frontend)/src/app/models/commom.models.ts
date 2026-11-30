export interface BaseResponse {
    success?: boolean;
    totalCount: number;
    response?: any;
    data?:any
    errors?: string[];
    statusCode?: number;
    message: string;
  }