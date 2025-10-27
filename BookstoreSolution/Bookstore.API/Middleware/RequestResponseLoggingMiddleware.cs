using Bookstore.Common.Interfaces;
using System.Diagnostics;
using System.Text;

namespace Bookstore.API.Middleware
{
    /// <summary>
    /// Logs basic request/response info to the configured ILoggerService (FileLogger).
    /// Avoid logging sensitive content (passwords). Keeps bodies short to avoid large logs.
    /// </summary>
    public class RequestResponseLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILoggerService _logger;

        public RequestResponseLoggingMiddleware(RequestDelegate next, ILoggerService logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            // Log Request
            var request = context.Request;
            var requestInfo = $"{request.Method} {request.Path}{request.QueryString} from {context.Connection.RemoteIpAddress}";
            try
            {
                // Read request body (if present) - enable buffering
                string? requestBody = null;
                if (request.ContentLength > 0 && request.Body.CanSeek == false)
                {
                    request.EnableBuffering();
                    using var reader = new StreamReader(request.Body, Encoding.UTF8, detectEncodingFromByteOrderMarks: false, leaveOpen: true);
                    var body = await reader.ReadToEndAsync();
                    requestBody = body.Length > 2000 ? body.Substring(0, 2000) + "..." : body;
                    request.Body.Position = 0;
                }

                _logger.LogInfo($"Request: {requestInfo} Body: {Truncate(requestBody, 2000)}");
            }
            catch (Exception ex)
            {
                _logger.LogError("Failed reading request body", ex);
            }

            // Capture the response
            var originalBodyStream = context.Response.Body;
            await using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            try
            {
                await _next(context); // invoke next middleware

                sw.Stop();
                context.Response.Body.Seek(0, SeekOrigin.Begin);
                var responseText = await new StreamReader(context.Response.Body).ReadToEndAsync();
                context.Response.Body.Seek(0, SeekOrigin.Begin);

                var statusCode = context.Response.StatusCode;
                var respShort = Truncate(responseText, 2000);

                _logger.LogInfo($"Response: {request.Method} {request.Path} => {statusCode} ({sw.ElapsedMilliseconds}ms). ResponseBody: {respShort}");
            }
            catch (Exception ex)
            {
                sw.Stop();
                _logger.LogError($"Unhandled exception while processing request {requestInfo}", ex);
                // rethrow so that global exception handlers (if any) can run
                throw;
            }
            finally
            {
                // copy back to original stream
                await responseBody.CopyToAsync(originalBodyStream);
                context.Response.Body = originalBodyStream;
            }
        }

        private static string Truncate(string? input, int maxLen)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            if (input.Length <= maxLen) return input;
            return input.Substring(0, maxLen) + "...";
        }
    }
}
