export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T | null;
  errors: ApiError[] | null;
}

export interface ApiError {
  code: string;
  message: string;
}