using System.Diagnostics;

namespace Product.Api.Middleware
{
    public class RequestTimeMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestTimeMiddleware> _logger;

        public RequestTimeMiddleware(RequestDelegate next, ILogger<RequestTimeMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();

            await _next(context);

            sw.Stop();

            var logEntry = $"{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss} | {context.Request.Method} | {context.Request.Path} | {sw.ElapsedMilliseconds}ms";

            _logger.LogInformation("{LogEntry}", logEntry);

            var logsDir = Path.Combine(Directory.GetCurrentDirectory(), "logs");
            Directory.CreateDirectory(logsDir);
            await File.AppendAllTextAsync(Path.Combine(logsDir, "request-time.txt"), logEntry + Environment.NewLine);
        }
    }
}
