using Electrical_Tools_Store_Management_System.Core.IRepository;
using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class BrandRepository : BaseRepository<Brand> , IBrandRepository
    {
            
        public BrandRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext)
        {
        }
        public async Task<IEnumerable<Brand>> SearchByNameAsync(string name)
        {
            return await _dbContext.Brands
                .Where(b => b.BrandName.Contains(name))
                .AsNoTracking()
                .OrderBy(b => b.BrandName)
                .ToListAsync();
        }


    }
}
