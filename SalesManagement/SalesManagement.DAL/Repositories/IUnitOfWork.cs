
using SalesManagement.Model.Entities;

namespace SalesManagement.DAL.Repositories
{
    public interface IUnitOfWork
    {
        IProductRepository Products { get; }
        ICustomerRepository Customers { get; }
        ISaleRepository Sales { get; }
        ISaleDetailsRepository SaleDetails { get; }

        IGenericRepository<Category> Categories { get; }
        IGenericRepository<Unit> Units { get; }

        Task SaveAsync();
    }
}
