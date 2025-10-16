using System.Diagnostics;
using System.Text;

namespace PersonalLibraryManagement.API.Middleware
{
    /// <summary>
    /// Middleware for logging HTTP requests and responses
    /// </summary>
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var stopwatch = Stopwatch.StartNew();
            var requestId = Guid.NewGuid().ToString();

            // Log request
            await LogRequestAsync(context, requestId);

            // Capture response
            var originalResponseBodyStream = context.Response.Body;
            using var responseBodyStream = new MemoryStream();
            context.Response.Body = responseBodyStream;

            try
            {
                await _next(context);
            }
            finally
            {
                stopwatch.Stop();

                // Log response
                await LogResponseAsync(context, requestId, stopwatch.ElapsedMilliseconds);

                // Copy response back to original stream
                await responseBodyStream.CopyToAsync(originalResponseBodyStream);
            }
        }

        private async Task LogRequestAsync(HttpContext context, string requestId)
        {
            var request = context.Request;
            var requestBody = await ReadRequestBodyAsync(request);

            _logger.LogInformation(
                "Request {RequestId}: {Method} {Path}{QueryString} | " +
                "Headers: {Headers} | " +
                "Body: {RequestBody}",
                requestId,
                request.Method,
                request.Path,
                request.QueryString,
                GetHeadersAsString(request.Headers),
                requestBody
            );
        }

        private async Task LogResponseAsync(HttpContext context, string requestId, long elapsedMilliseconds)
        {
            var response = context.Response;
            var responseBody = await ReadResponseBodyAsync(response);

            _logger.LogInformation(
                "Response {RequestId}: {StatusCode} | " +
                "Headers: {Headers} | " +
                "Body: {ResponseBody} | " +
                "Elapsed: {ElapsedMs}ms",
                requestId,
                response.StatusCode,
                GetHeadersAsString(response.Headers),
                responseBody,
                elapsedMilliseconds
            );
        }

        private async Task<string> ReadRequestBodyAsync(HttpRequest request)
        {
            if (request.ContentLength == 0)
                return string.Empty;

            request.EnableBuffering();
            request.Body.Position = 0;

            using var reader = new StreamReader(request.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            request.Body.Position = 0;

            return body;
        }

        private async Task<string> ReadResponseBodyAsync(HttpResponse response)
        {
            if (response.Body.Length == 0)
                return string.Empty;

            response.Body.Position = 0;
            using var reader = new StreamReader(response.Body, Encoding.UTF8, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            response.Body.Position = 0;

            return body;
        }

        private static string GetHeadersAsString(IHeaderDictionary headers)
        {
            var headerStrings = headers.Select(h => $"{h.Key}: {string.Join(", ", h.Value.ToArray())}");
            return string.Join("; ", headerStrings);
        }
    }
}
