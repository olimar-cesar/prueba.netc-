using Product.Domain.Entities;

namespace Product.Application.Common.Interfaces
{
    public interface IProductRepository
    {
        Task<Product.Domain.Entities.Product> CreateAsync(Product.Domain.Entities.Product product);
        Task<Product.Domain.Entities.Product> UpdateAsync(Product.Domain.Entities.Product product);
        Task<Product.Domain.Entities.Product> GetByIdAsync(int productId);
    }
}
