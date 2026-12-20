
using SalesManagement.DAL.Data;
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IProductRepository Products { get; }
        public ICustomerRepository Customers { get; }
        public ISaleRepository Sales { get; }
        public ISaleDetailsRepository SaleDetails { get; }

        public IGenericRepository<Category> Categories { get; }
        public IGenericRepository<Unit> Units { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IProductRepository products,
            ICustomerRepository customers,
            ISaleRepository sales,
            ISaleDetailsRepository saleDetails,
            IGenericRepository<Category> categories,
            IGenericRepository<Unit> units)
        {
            _context = context;

            Products = products;
            Customers = customers;
            Sales = sales;
            SaleDetails = saleDetails;

            Categories = categories;
            Units = units;
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
