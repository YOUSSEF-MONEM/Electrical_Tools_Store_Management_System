using ElectricalToolsStore.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace Electrical_Tools_Store_Management_System.Core.IRepository
{
    public interface IBaseRepository<T> where T : class, IEntity
    {
        Task<T?> AddAsync(T entity);
        Task<T?> GetByIdAsync(int id);
        Task<IEnumerable<T?>> ViewAllAsync( int page = 1,int pageSize = 20);
        Task<bool> DeleteAsync(T entity);
        Task<T?> ViewByIdAsync(int id);


    }
}
