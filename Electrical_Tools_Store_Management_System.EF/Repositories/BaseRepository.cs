using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using ElectricalToolsStore.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrical_Tools_Store_Management_System.EF.Repository
{
    public class BaseRepository<T> : IBaseRepository<T> where T : class, IEntity
    {
        protected readonly ElectricalToolsStoreDbContext _dbContext;

        public BaseRepository(ElectricalToolsStoreDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public virtual async Task<T?> AddAsync(T entity)
        {
            await _dbContext.Set<T>().AddAsync(entity);
            return entity;
        }

        public virtual async Task<bool> DeleteAsync(T entity)
        {
             _dbContext.Set<T>().Remove(entity);
            return true;
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _dbContext.Set<T>().FindAsync(id);
        }

        public virtual async Task<IEnumerable<T?>> ViewAllAsync(int page = 1,int pageSize = 10)
        {
            return await _dbContext.Set<T>()
                .AsNoTracking()
                .OrderBy(x => x.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public virtual async Task<T?> ViewByIdAsync(int id)
        {
            return await _dbContext.Set<T>()
                                 .AsNoTracking()
                                 .FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}


//public virtual async Task<T?> UpdateAsync(T entity) // نستعمل ال Get مع ال Traking
//{
//    return await Task.Run(() =>
//    {
//        _dbContext.Set<T>().Update(entity);
//        return entity;
//    });
//}