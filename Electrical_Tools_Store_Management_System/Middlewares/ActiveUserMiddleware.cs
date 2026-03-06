// ════════════════════════════════════════════════════════════
// Middlewares/ActiveUserMiddleware.cs
// بيتحقق في كل Request إن الـ User لسه Active
// ════════════════════════════════════════════════════════════
using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Core.Interfaces;
using System.Security.Claims;

namespace ElectricalToolsStore.Middlewares
{
    public class ActiveUserMiddleware
    {
        private readonly RequestDelegate _next;

        public ActiveUserMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IUnitOfWork unitOfWork)
        {
            // بنتحقق بس لو الـ User معاه Token صالح
            if (context.User.Identity?.IsAuthenticated == true)
            {
                var userIdClaim = context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (int.TryParse(userIdClaim, out var userId))
                {
                    var user = await unitOfWork.Users.GetByIdAsync(userId);

                    // لو الـ User اتـ Deactivate أثناء الجلسة
                    if (user is null || !user.IsActive)
                    {
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        context.Response.ContentType = "application/json";
                        await context.Response.WriteAsJsonAsync(new
                        {
                            statusCode = 401,
                            message = "تم إيقاف هذا الحساب، يرجى التواصل مع الدعم"
                        });
                        return; // ✅ نوقف الـ Request هنا
                    }
                }
            }

            await _next(context);
        }
    }

    // Extension Method
    public static class ActiveUserMiddlewareExtensions
    {
        public static IApplicationBuilder UseActiveUserCheck(
            this IApplicationBuilder app)
            => app.UseMiddleware<ActiveUserMiddleware>();
    }
}