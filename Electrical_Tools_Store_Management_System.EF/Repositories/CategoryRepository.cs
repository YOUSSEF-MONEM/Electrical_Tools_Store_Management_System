using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class CategoryRepository : BaseRepository<Category> , ICategoryRepository
    {
        public CategoryRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext)
        { 
        }
        public async Task<Category?> GetByIdWithSubCategoriesAsync(int id)
        {
            return await _dbContext.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.Products)
                .Include(c => c.ParentCategory)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<IEnumerable<Category>> GetAllWithSubCategoriesAsync()
        {
            return await _dbContext.Categories
                .Include(c => c.SubCategories)
                .Include(c => c.ParentCategory)
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetRootCategoriesAsync()
        {
            return await _dbContext.Categories
                .Where(c => c.ParentCategoryId == null)
                .Include(c => c.SubCategories)
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId)
        {
            return await _dbContext.Categories
                .Where(c => c.ParentCategoryId == parentId)
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }

        public async Task<IEnumerable<Category>> SearchByNameAsync(string name)
        {
            return await _dbContext.Categories
                .Where(c => c.CategoryName.Contains(name))
                .AsNoTracking()
                .OrderBy(c => c.CategoryName)
                .ToListAsync();
        }
    }
}
