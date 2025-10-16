using System.Net;
using System.Text.Json;
using PersonalLibraryManagement.API.DTOs;

namespace PersonalLibraryManagement.API.Middleware
{
    /// <summary>
    /// Middleware for global exception handling
    /// </summary>
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                _logger.LogError(ex, "An unhandled exception occurred");
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var response = context.Response;
            response.ContentType = "application/json";

            var apiResponse = new ApiResponse<object>
            {
                Success = false,
                Timestamp = DateTime.UtcNow
            };

            switch (exception)
            {
                case ArgumentNullException nullEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    apiResponse.Message = "Required parameter is missing";
                    apiResponse.Errors = new List<string> { nullEx.Message };
                    break;

                case ArgumentException argEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    apiResponse.Message = "Invalid argument provided";
                    apiResponse.Errors = new List<string> { argEx.Message };
                    break;

                case UnauthorizedAccessException:
                    response.StatusCode = (int)HttpStatusCode.Unauthorized;
                    apiResponse.Message = "Unauthorized access";
                    apiResponse.Errors = new List<string> { "You do not have permission to access this resource" };
                    break;

                case KeyNotFoundException:
                    response.StatusCode = (int)HttpStatusCode.NotFound;
                    apiResponse.Message = "Resource not found";
                    apiResponse.Errors = new List<string> { "The requested resource could not be found" };
                    break;

                case InvalidOperationException invalidOpEx:
                    response.StatusCode = (int)HttpStatusCode.BadRequest;
                    apiResponse.Message = "Invalid operation";
                    apiResponse.Errors = new List<string> { invalidOpEx.Message };
                    break;

                case TimeoutException:
                    response.StatusCode = (int)HttpStatusCode.RequestTimeout;
                    apiResponse.Message = "Request timeout";
                    apiResponse.Errors = new List<string> { "The request timed out" };
                    break;

                default:
                    response.StatusCode = (int)HttpStatusCode.InternalServerError;
                    apiResponse.Message = "An internal server error occurred";
                    apiResponse.Errors = new List<string> { "An unexpected error occurred. Please try again later." };
                    break;
            }

            var jsonResponse = JsonSerializer.Serialize(apiResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await response.WriteAsync(jsonResponse);
        }
    }
}
