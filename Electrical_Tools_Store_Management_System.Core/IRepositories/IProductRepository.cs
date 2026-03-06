using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface IProductRepository : IBaseRepository<Product>
    {
        Task<List<Product>> GetActiveProductsAsync(int page = 1, int pageSize = 20);
        Task<List<Product>> GetByCategoryAsync(int categoryId, int page = 1, int pageSize = 20);
        Task<List<Product>> GetByBrandAsync(int brandId, int page = 1, int pageSize = 20);
        Task<List<Product>> SearchByNameAsync(string name, int page = 1, int pageSize = 20);
        Task<List<Product>> GetFeaturedProductsAsync();

        Task<List<Product>> GetLowStockProductsAsync();
        Task<Product?> ViewByIdAsync(int id);

        Task<int> CountAsync();
        Task<int> CountActiveAsync();
        Task<int> CountByCategoryAsync(int categoryId);
        Task<int> CountByBrandAsync(int brandId);
        Task<int> CountByNameAsync(string name);


        Task<bool> Exists(string name, int brandId);




    }
}
