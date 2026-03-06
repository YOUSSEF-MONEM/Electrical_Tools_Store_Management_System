using Electrical_Tools_Store_Management_System.Core;
using ElectricalToolsStore.Application.DTOs.Users;
using ElectricalToolsStore.Application.InterfacesServices;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Exceptions;
using ElectricalToolsStore.Core.Interfaces;
using Microsoft.AspNetCore.Http;

namespace ElectricalToolsStore.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUnitOfWork _uow;
        private readonly IFileStorageService _fileStorage;

        public UserService(IUnitOfWork uow, IFileStorageService fileStorage)
        {
            _uow = uow;
            _fileStorage = fileStorage;
        }

        public async Task<UserProfileDto> GetMyProfile(int userId)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(userId)
                ?? throw new NotFoundException("User", userId);

            return MapToDto(user);
        }

        public async Task<UserProfileDto> GetUserById(int userId)
        {
            var user = await _uow.Users.GetUserWithDetailsAsync(userId)
                ?? throw new NotFoundException("User", userId);

            return MapToDto(user);
        }

        public async Task UpdateProfile(int userId, UpdateProfileDto dto)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            // ✅ Address.Create بدون userId — بالـ Parameters بتاعت Address بتاعتك
            var address = Address.Create(
                governorate: dto.Governorate,
                city: dto.City,
                neighborhoodOrVillage: dto.NeighborhoodOrVillage,
                street: dto.Street,
                buildingNumber: dto.BuildingNumber,
                floorNumber: dto.FloorNumber,
                apartmentNumber: dto.ApartmentNumber
            );

            user.Update(dto.FirstName, dto.LastName, dto.Phone, address);
            await _uow.SaveChangesAsync();
        }

        public async Task ChangePassword(int userId, ChangePasswordDto dto)
        {
            if (dto.NewPassword != dto.ConfirmNewPassword)
                throw new DomainException("كلمة المرور الجديدة وتأكيدها غير متطابقين");

            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            user.ChangePassword(dto.CurrentPassword, dto.NewPassword);
            await _uow.SaveChangesAsync();
        }

        public async Task<string> UploadProfileImage(int userId, IFormFile image)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            _fileStorage.DeleteFile(user.ProfileImageUrl);
            var imageUrl = await _fileStorage.SaveFileAsync(image, "uploads/profiles");

            user.SetProfileImage(imageUrl);
            await _uow.SaveChangesAsync();

            return imageUrl;
        }

        public async Task DeleteProfileImage(int userId)
        {
            var user = await _uow.Users.GetByIdAsync(userId)
                ?? throw new NotFoundException("User", userId);

            _fileStorage.DeleteFile(user.ProfileImageUrl);
            user.RemoveProfileImage();
            await _uow.SaveChangesAsync();
        }

        public async Task DeactivateUser(int targetUserId)
        {
            var user = await _uow.Users.GetByIdAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            if (!user.IsActive)
                throw new DomainException("الحساب موقوف بالفعل");

            user.Deactivate();
            await _uow.SaveChangesAsync();
        }

        public async Task ActivateUser(int targetUserId)
        {
            var user = await _uow.Users.GetByIdAsync(targetUserId)
                ?? throw new NotFoundException("User", targetUserId);

            if (user.IsActive)
                throw new DomainException("الحساب مفعل بالفعل");

            user.Activate();
            await _uow.SaveChangesAsync();
        }

        // ══ Mapper ════════════════════════════════════════
        private static UserProfileDto MapToDto(User user) => new()
        {
            Id = user.Id,        // ✅ Id مش UserId — بالـ DTO بتاعتك
            FirstName = user.FirstName,
            LastName = user.LastName,
            FullName = user.FullName,
            Email = user.Email,
            Phone = user.Phone,
            Age = user.Age,
            BirthDate = user.BirthDate,
            ProfileImageUrl = user.ProfileImageUrl,
            Role = user.MyRoles.FirstOrDefault()?.Role.ToString() ?? "Customer",
            CreatedAt = user.CreatedAt
        };
    }
}