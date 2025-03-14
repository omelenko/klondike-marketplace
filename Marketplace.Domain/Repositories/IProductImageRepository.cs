using Marketplace.Domain.Entities;

namespace Marketplace.Domain.Repositories;

public interface IProductImageRepository
{
        Task<ProductImage?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductImage>> GetAllAsync();
        Task AddAsync(ProductImage productImage);
        Task UpdateAsync(ProductImage productImage);
        Task DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
}
