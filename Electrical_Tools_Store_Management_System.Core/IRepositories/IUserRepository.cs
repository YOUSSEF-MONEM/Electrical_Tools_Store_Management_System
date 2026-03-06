using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface IUserRepository : IBaseRepository<User>
    {
        Task<bool> ExistsByEmailAsync(string email);
        Task<bool> ExistsByPhoneAsync(string phone);

        Task<User> FindUserByEmailAsync(string email);

        Task<User?> FindUserByRefreshTokenAsync(string refreshToken);
        Task<User?> GetUserWithDetailsAsync(int userId);
    }
}
