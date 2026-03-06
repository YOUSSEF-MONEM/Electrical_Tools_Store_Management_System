using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<bool> ExistsByEmailAsync(string email)
        {
           var find = await _dbContext.Users.AnyAsync(u => u.Email == email);
            return find;
        }
        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
           var find = await _dbContext.Users.AnyAsync(u => u.Phone == phone);
            return find;
        }
        public async Task<User> FindUserByEmailAsync(string email)
        {
            var user = await _dbContext.Users
                .Include(u => u.RefreshTokens)
                .Include(U => U.MyRoles) 
                //.AsNoTracking() غلط جدااااا عشان الرفرش توكن اللي بيتكريت جديد وعايز احفظه في اللست بتاعت المستخدم فاكيد هعوزه يتراك التغير ده
                .FirstOrDefaultAsync(u => u.Email == email);
                
            return user;
        }

        public async Task<User?> FindUserByRefreshTokenAsync(string refreshToken)
        {
            return await _dbContext.Users
                .Include(u => u.RefreshTokens)
                .Include(u => u.MyRoles)
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.RefreshTokens!.Any(t => t.Token == refreshToken));
        }

        public async Task<User?> GetUserWithDetailsAsync(int userId)
        {
            return await _dbContext.Users
                .Include(u => u.Address)
                //.Include(u => u.Orders)
               // .Include(u => u.Cart)
                    //.ThenInclude(c => c!.Items)
                      //  .ThenInclude(ci => ci.Product)
                          //  .ThenInclude(p => p.ProductImages.Where(pi => pi.IsMain))
                //.Include(u => u.WholesaleAccount)
                .FirstOrDefaultAsync(u => u.Id == userId);
        }
    }
}
