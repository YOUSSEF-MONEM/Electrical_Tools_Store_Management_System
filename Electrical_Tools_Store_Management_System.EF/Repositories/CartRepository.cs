using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class CartRepository : BaseRepository<Cart>, ICartRepository
    {
        public CartRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext)
        {
        }

        public async Task<Cart?> GetCartWithItemsAsync(int userId)
        {
            return await _dbContext.Carts
                .Include(c => c.Items)
                    .ThenInclude(ci => ci.Product)
                        .ThenInclude(p => p.ProductImages
                            .Where(pi => pi.IsMain))
                .FirstOrDefaultAsync(c => c.UserId == userId);
        }
    }
}
