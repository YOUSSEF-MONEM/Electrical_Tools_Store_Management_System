using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Application.DTOs.Product;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace ElectricalToolsStore.Infrastructure.Repositories
{
    public class ProductRepository : BaseRepository<Product>, IProductRepository
    {
        public ProductRepository(ElectricalToolsStoreDbContext dbContext) : base(dbContext)
        {
        }

        // ✅ للأدمن — بيجيب كل المنتجات مع Pagination
        public override async Task<IEnumerable<Product>> ViewAllAsync(
            int page = 1,
            int pageSize = 20)
        {
            return await _dbContext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .AsNoTracking()
                .OrderBy(p => p.Id) // ✅ ترتيب ثابت دايماً
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ للعميل — بيجيب المنتجات النشطة بس مع Pagination
        public async Task<List<Product>> GetActiveProductsAsync(
            int page = 1,
            int pageSize = 20)
        {
            return await _dbContext.Products
                .Where(p => p.IsActive)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                // ✅ بنجيب الصورة الرئيسية بس مش كل الصور
                .Include(p => p.ProductImages.Where(pi => pi.IsMain))
                .AsNoTracking()
                .OrderBy(p => p.Id) // ✅ ترتيب ثابت دايماً
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ للأدمن — GetById مع Tracking عشان يقدر يعدل
        public override async Task<Product?> GetByIdAsync(int id)
        {
            return await _dbContext.Products
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // ✅ للعميل — ViewById بدون Tracking
        public override async Task<Product?> ViewByIdAsync(int id)
        {
            return await _dbContext.Products
                .Where(p => p.IsActive)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductImages)
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // ✅ NEW: فلترة بالـ Category
        public async Task<List<Product>> GetByCategoryAsync(
            int categoryId,
            int page = 1,
            int pageSize = 20)
        {
            return await _dbContext.Products
                .Where(p => p.CategoryId == categoryId && p.IsActive)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages.Where(pi => pi.IsMain))
                .AsNoTracking()
                .OrderBy(p => p.Id) // ✅ ترتيب ثابت دايماً
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ NEW: فلترة بالـ Brand
        public async Task<List<Product>> GetByBrandAsync(
            int brandId,
            int page = 1,
            int pageSize = 20)
        {
            return await _dbContext.Products
                .Where(p => p.BrandId == brandId && p.IsActive)
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(pi => pi.IsMain))
                .AsNoTracking()
                .OrderBy(p => p.Id) // ✅ ترتيب ثابت دايماً
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ NEW: البحث بالاسم
        public async Task<List<Product>> SearchByNameAsync(
            string name,
            int page = 1,
            int pageSize = 20)
        {
            return await _dbContext.Products
                .Where(p => p.Name.Contains(name) && p.IsActive)
                .Include(p => p.Brand)
                .Include(p => p.Category)
                .Include(p => p.ProductImages.Where(pi => pi.IsMain))
                .AsNoTracking()
                .OrderBy(p => p.Id) // ✅ ترتيب ثابت دايماً
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        // ✅ NEW: المنتجات المميزة للصفحة الرئيسية
        public async Task<List<Product>> GetFeaturedProductsAsync()
        {
            return await _dbContext.Products
                .Where(p => p.IsFeatured && p.IsActive)
                .Include(p => p.Brand)
                .Include(p => p.ProductImages.Where(pi => pi.IsMain))
                .AsNoTracking()
                .ToListAsync();
        }

        // ✅ NEW: المنتجات اللي المخزون فيها وصل للـ threshold للأدمن
        public async Task<List<Product>> GetLowStockProductsAsync()
        {
            return await _dbContext.Products
                .Where(p => p.StockQuantity <= p.LowStockThreshold && p.IsActive)
                .AsNoTracking()
                .ToListAsync();
        }

        public Task<int> CountAsync() =>
            _dbContext.Products.CountAsync();

        public Task<int> CountActiveAsync() =>
            _dbContext.Products.CountAsync(p => p.IsActive);

        public Task<int> CountByCategoryAsync(int categoryId) =>
            _dbContext.Products.CountAsync(p => p.CategoryId == categoryId && p.IsActive);

        public Task<int> CountByBrandAsync(int brandId) =>
            _dbContext.Products.CountAsync(p => p.BrandId == brandId && p.IsActive);

        public Task<int> CountByNameAsync(string name) =>
            _dbContext.Products.CountAsync(p => p.Name.Contains(name) && p.IsActive);

        public async Task<bool> Exists(string name,int brandId)
        {
            return await _dbContext.Products.AnyAsync(p => p.Name == name
                          && p.BrandId == brandId);
        }
    }
}





