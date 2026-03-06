using Electrical_Tools_Store_Management_System.Core;
using Electrical_Tools_Store_Management_System.EF.Repository;
using ElectricalToolsStore.Core.IRepositories;
using ElectricalToolsStore.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Electrical_Tools_Store_Management_System.EF
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ElectricalToolsStoreDbContext _context;

        public UnitOfWork(ElectricalToolsStoreDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }


        private IProductRepository? _products;
        private IUserRepository? _users;
        private IBrandRepository? _brands;
        private ICategoryRepository? _categories;
        private ICartRepository? _carts;
        private IOrderRepository? _orders;
        private IInvoiceRepository? _invoices;





        public IProductRepository Products => _products ??= new ProductRepository(_context);
        public IUserRepository Users => _users ??= new UserRepository(_context);
        public IBrandRepository Brands => _brands ??= new BrandRepository(_context);
        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);
        public ICartRepository Carts => _carts ??= new CartRepository(_context);
        public IOrderRepository Orders => _orders ??= new OrderRepository(_context);
        public IInvoiceRepository Invoices => _invoices ??= new InvoiceRepository(_context);




        public async Task<int> SaveChangesAsync() =>
            await _context.SaveChangesAsync();

        public int SaveChanges() =>
            _context.SaveChanges();

    }
}
