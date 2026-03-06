using ElectricalToolsStore.Core.Exceptions;
using System.Text.Json;

namespace ElectricalToolsStore.Middlewares
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(
            RequestDelegate next,
            ILogger<ExceptionMiddleware> logger,
            IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (NotFoundException ex)
            {
                await HandleExceptionAsync(context, ex,
                    statusCode: StatusCodes.Status404NotFound,
                    logAsError: false);
            }
            catch (UnauthorizedException ex)
            {
                await HandleExceptionAsync(context, ex,
                    statusCode: StatusCodes.Status403Forbidden,
                    logAsError: false);
            }
            catch (DomainException ex)
            {
                // ✅ DomainException تمسك BadRequestException و InsufficientStockException
                // لأنهم بيورثوا منها
                await HandleExceptionAsync(context, ex,
                    statusCode: StatusCodes.Status400BadRequest,
                    logAsError: false);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex,
                    statusCode: StatusCodes.Status500InternalServerError,
                    logAsError: true);
            }
        }

        // ══ Private Helper ════════════════════════════════
        private async Task HandleExceptionAsync(
            HttpContext context,
            Exception ex,
            int statusCode,
            bool logAsError)
        {
            // Logging
            if (logAsError)
                _logger.LogError(ex,
                    "Unhandled exception at {Method} {Path}",
                    context.Request.Method,
                    context.Request.Path);
            else
                _logger.LogWarning(
                    "[{ExceptionType}] {Path} — {Message}",
                    ex.GetType().Name,
                    context.Request.Path,
                    ex.Message);

            // Response
            context.Response.StatusCode = statusCode;
            context.Response.ContentType = "application/json";

            var body = new
            {
                statusCode,
                message = statusCode == StatusCodes.Status500InternalServerError && !_env.IsDevelopment()
                            ? "حدث خطأ غير متوقع، يرجى المحاولة مرة أخرى لاحقاً"
                            : ex.Message,
                // StackTrace في Development بس
                details = _env.IsDevelopment() ? ex.StackTrace : null,
                timestamp = DateTime.UtcNow
            };

            var json = JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
            });

            await context.Response.WriteAsync(json);
        }
    }

    // ══ Extension Method — عشان Program.cs يبقى نضيف ════
    public static class ExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(
            this IApplicationBuilder app)
            => app.UseMiddleware<ExceptionMiddleware>();
    }
}






//using ElectricalToolsStore.Core.Exceptions;

//namespace ElectricalToolsStore.Middlewares
//{
//    public class ExceptionMiddleware
//    {
//        private readonly RequestDelegate _next;
//        private readonly ILogger<ExceptionMiddleware> _logger;
//        private readonly IHostEnvironment _env;

//        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
//        {
//            _next = next;
//            _logger = logger;
//            _env = env;
//        }

//        public async Task InvokeAsync(HttpContext context)
//        {
//            try
//            {
//                await _next(context);
//            }
//            catch (NotFoundException ex)
//            {
//                context.Response.StatusCode = StatusCodes.Status404NotFound;
//                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
//            }
//            catch (DomainException ex)
//            {
//                context.Response.StatusCode = StatusCodes.Status400BadRequest;
//                await context.Response.WriteAsJsonAsync(new { message = ex.Message });
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);

//                context.Response.StatusCode = StatusCodes.Status500InternalServerError;

//                // ✅ في الـ Development نبعت التفاصيل، في الـ Production نبعت رسالة عامة بس
//                var response = _env.IsDevelopment()
//                    ? new { message = ex.Message }
//                    : new { message = "حدث خطأ غير متوقع، يرجى المحاولة مرة أخرى لاحقاً" };

//                await context.Response.WriteAsJsonAsync(response);
//            }
//        }
//    }

//}
