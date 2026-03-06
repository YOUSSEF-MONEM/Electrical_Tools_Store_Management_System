using ElectricalToolsStore.Application.DTOs.Users;
using ElectricalToolsStore.Application.InterfacesServices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Storage.Json;
using System.Security.Claims;

namespace ElectricalToolsStore.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]  // كل الـ Endpoints محتاجة Login
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        // ══════════════════════════════════════════════════
        //  GET api/users/me
        //  صاحب الحساب يجيب بياناته
        // ══════════════════════════════════════════════════
        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = GetCurrentUserId();
            var profile = await _userService.GetMyProfile(userId);
            return Ok(profile);
        }

        // ══════════════════════════════════════════════════
        //  GET api/users/{id}
        //  Admin يجيب بيانات أي يوزر
        // ══════════════════════════════════════════════════
        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetUserById(int id)
        {
            var profile = await _userService.GetUserById(id);
            return Ok(profile);
        }

        // ══════════════════════════════════════════════════
        //  PUT api/users/me
        //  تعديل البيانات الشخصية
        // ══════════════════════════════════════════════════
        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
        {
            var userId = GetCurrentUserId();
            await _userService.UpdateProfile(userId, dto);
            return Ok(new { message = "تم تحديث البيانات بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/me/change-password
        //  تغيير كلمة المرور
        // ══════════════════════════════════════════════════
        [HttpPatch("me/change-password")]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
        {
            var userId = GetCurrentUserId();
            await _userService.ChangePassword(userId, dto);
            return Ok(new { message = "تم تغيير كلمة المرور بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  POST api/users/me/profile-image
        //  رفع صورة البروفايل
        // ══════════════════════════════════════════════════
        [HttpPost("me/profile-image")]
        public async Task<IActionResult> UploadProfileImage(IFormFile image)
        {
            if (image is null || image.Length == 0)
                return BadRequest(new { message = "لم يتم اختيار صورة" });

            var userId = GetCurrentUserId();
            var imageUrl = await _userService.UploadProfileImage(userId, image);

            return Ok(new { imageUrl });
        }

        // ══════════════════════════════════════════════════
        //  DELETE api/users/me/profile-image
        //  حذف صورة البروفايل
        // ══════════════════════════════════════════════════
        [HttpDelete("me/profile-image")]
        public async Task<IActionResult> DeleteProfileImage()
        {
            var userId = GetCurrentUserId();
            await _userService.DeleteProfileImage(userId);
            return Ok(new { message = "تم حذف الصورة بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/{id}/deactivate   [Admin]
        //  Admin يوقف حساب يوزر
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/deactivate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeactivateUser(int id)
        {
            // Admin ما يوقفش نفسه
            if (id == GetCurrentUserId())
                return BadRequest(new { message = "لا يمكنك إيقاف حسابك الخاص" });

            await _userService.DeactivateUser(id);
            return Ok(new { message = "تم إيقاف الحساب بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  PATCH api/users/{id}/activate   [Admin]
        //  Admin يفعل حساب يوزر
        // ══════════════════════════════════════════════════
        [HttpPatch("{id:int}/activate")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ActivateUser(int id)
        {
            await _userService.ActivateUser(id);
            return Ok(new { message = "تم تفعيل الحساب بنجاح" });
        }

        // ══════════════════════════════════════════════════
        //  Private Helper — بناخد الـ UserId من الـ JWT
        // ══════════════════════════════════════════════════
        private int GetCurrentUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
            if (claim is null || !int.TryParse(claim, out var userId))
                throw new UnauthorizedAccessException("توكن غير صالح");
            return userId;
        }
    }
}