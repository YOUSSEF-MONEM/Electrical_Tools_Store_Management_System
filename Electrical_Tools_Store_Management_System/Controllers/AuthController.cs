using ElectricalToolsStore.Application.DTOs.Auth;
using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Mvc;
using System.Web;

namespace ElectricalToolsStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IWebHostEnvironment _env;
        private readonly IAuthServicecs _authService;

        public AuthController(IAuthServicecs authService, IWebHostEnvironment env)
        {
            _authService = authService;
            _env = env;
        }

        // ══════════════════════════════════════════════════
        //                    Endpoints
        // ══════════════════════════════════════════════════

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterUserDto dto)
        {
            var result = await _authService.Register(dto);
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

            // ✅ مش بنرجع الـ RefreshToken في الـ Body عشان موجود في الـ Cookie
            return Ok(new
            {
                result.Token,
                result.Email,
                result.FullName
            });
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginDto dto)
        {
            var result = await _authService.Login(dto);
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

            // ✅ مش بنرجع الـ RefreshToken في الـ Body عشان موجود في الـ Cookie
            return Ok(new
            {
                result.Token,
                result.Email,
                result.FullName
            });
        }

        [HttpPost("refresh-token")]
        public async Task<IActionResult> RefreshToken()
        {
            // ✅ بناخد الـ token من الـ Cookie مش من الـ Body
            var refreshToken = Request.Cookies["refreshToken"];

            if (string.IsNullOrEmpty(refreshToken))
                return Unauthorized("الـ Refresh Token غير موجود");

            var result = await _authService.RefreshToken(refreshToken);
            SetRefreshTokenInCookie(result.RefreshToken, result.RefreshTokenExpiration);

            return Ok(new
            {
                result.Token,
                result.Email,
                result.FullName
            });
        }

        // ══════════════════════════════════════════════════
        //                 Private Helpers
        // ══════════════════════════════════════════════════

        private void SetRefreshTokenInCookie(string refreshToken, DateTime expires)
        {
            var cookieOptions = new CookieOptions
            {
                HttpOnly = true,
                Secure = !_env.IsDevelopment(), // HTTPS في Production بس
                SameSite = SameSiteMode.None,   // عشان يشتغل مع React / Angular
                Expires = expires.ToLocalTime(),
                IsEssential = true,
                Path = "/"
            };

            Response.Cookies.Append("refreshToken", refreshToken, cookieOptions);
        }
    }
}


