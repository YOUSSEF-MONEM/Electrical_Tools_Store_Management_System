    using ElectricalToolsStore.Core.IRepositories;
    using System;
    using System.Collections.Generic;
    using System.Text;

    namespace Electrical_Tools_Store_Management_System.Core
    {
        public interface IUnitOfWork
        {
            IProductRepository Products { get; }
            IUserRepository Users { get; }
            IBrandRepository Brands { get; }
            ICategoryRepository Categories { get; }
            ICartRepository Carts { get; }
            IOrderRepository Orders { get; }
            IInvoiceRepository Invoices { get; }




        Task<int> SaveChangesAsync();
            int SaveChanges();

        }
    }
