using Ilanga.InformationSystem.Domain.Models;

namespace Ilanga.InformationSystem.Domain.Contracts.Repository
{
    public interface IProductRepository
    {
        IQueryable<Product> Products { get; }
        Task<Product> FindByIdAsync(string id);
        Task<Product> Add(Product product);
        Task<Product> Delete(Product product);
    }
}
