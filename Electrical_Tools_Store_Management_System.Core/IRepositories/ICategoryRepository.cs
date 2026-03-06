using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface ICategoryRepository : IBaseRepository<Category>
    {
        Task<Category?> GetByIdWithSubCategoriesAsync(int id);
        Task<IEnumerable<Category>> GetAllWithSubCategoriesAsync();
        Task<IEnumerable<Category>> GetRootCategoriesAsync();
        Task<IEnumerable<Category>> GetSubCategoriesAsync(int parentId);
        Task<IEnumerable<Category>> SearchByNameAsync(string name);
    }
}
