namespace API.Middlewares
{
    public class LoggerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<LoggerMiddleware> _logger;

        public LoggerMiddleware(RequestDelegate next, ILogger<LoggerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation(
                "####### LOGGG ##########   Request started. Path: {Path}, Time: {StartTime}",
                context.Request.Path,
                DateTime.UtcNow
            );

            await _next(context);

            _logger.LogInformation(
               "####### LOGGG ##########    Request ended. Path: {Path}, Time: {StartTime}",
               context.Request.Path,
               DateTime.UtcNow
           );
        }
    }
}
