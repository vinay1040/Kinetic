namespace backend.DTOs.Common;
public static class ApiResponseExtensions
{
    public static ApiResponse<T> ErrorResponse<T>(
        this ApiResponse<T> response,
        string message)
    {
        response.Success = false;
        response.Message = message;
        response.Data = default;

        response.Errors ??= new List<ApiError>();

        response.Errors.Add(new ApiError(message));

        return response;
    }
    public static ApiResponse<T> AddErrors<T>(
        this ApiResponse<T> response,
        List<string> errors)
    {
        response.Success = false;
        response.Data = default;

        response.Errors ??= new List<ApiError>();

        foreach (var error in errors)
        {
            response.Errors.Add(new ApiError(error));
        }

        return response;
    }
}