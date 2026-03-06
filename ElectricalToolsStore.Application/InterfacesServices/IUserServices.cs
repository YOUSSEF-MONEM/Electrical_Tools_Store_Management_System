using ElectricalToolsStore.Application.DTOs.Users;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Application.InterfacesServices
{
    public interface IUserService
    {
        // لصاحب الحساب نفسه
        Task<UserProfileDto> GetMyProfile(int userId);
        Task UpdateProfile(int userId, UpdateProfileDto dto);
        Task ChangePassword(int userId, ChangePasswordDto dto);
        Task<string> UploadProfileImage(int userId, IFormFile image);
        Task DeleteProfileImage(int userId);

        // للـ Admin
        Task<UserProfileDto> GetUserById(int userId);
        Task DeactivateUser(int targetUserId);
        Task ActivateUser(int targetUserId);
    }
}
