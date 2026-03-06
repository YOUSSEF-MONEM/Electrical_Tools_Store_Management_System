using Electrical_Tools_Store_Management_System.Core.IRepository;
using ElectricalToolsStore.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ElectricalToolsStore.Core.IRepositories
{
    public interface ICartRepository : IBaseRepository<Cart>
    {
        // ✅ بنجيب الكارت مع الـ Items والمنتجات دفعة واحدة
        Task<Cart?> GetCartWithItemsAsync(int userId);
    }
}
