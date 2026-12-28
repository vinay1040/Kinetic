using backend.DTOs.Common;
namespace backend.MiddleWare;
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;
    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "An unhandled exception occurred while processing {Method} {Path}",
                context.Request.Method,
                context.Request.Path
            );
            if (!context.Response.HasStarted)
            {
                await HandleExceptionAsync(context, ex);
            }
        }
    }
    private static async Task HandleExceptionAsync(
        HttpContext context,
        Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            ArgumentException =>
                (StatusCodes.Status400BadRequest, "Invalid request."),
            KeyNotFoundException =>
                (StatusCodes.Status404NotFound, "Resource not found."),
            InvalidOperationException =>
                (StatusCodes.Status409Conflict,
                    "The requested operation cannot be completed."),
            _ =>
                (StatusCodes.Status500InternalServerError,
                    "An unexpected error occurred.")
        };
        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var response = ApiResponse<object>.FailureResponse(message);
        await context.Response.WriteAsJsonAsync(response);
    }
}