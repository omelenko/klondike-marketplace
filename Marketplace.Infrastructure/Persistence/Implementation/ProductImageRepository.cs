using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly DbContext _dbContext;

        public ProductImageRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати зображення продукту за ID
        public async Task<ProductImage?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<ProductImage>()
                .FirstOrDefaultAsync(pi => pi.Id == id);
        }

        // Отримати всі зображення продуктів
        public async Task<IEnumerable<ProductImage>> GetAllAsync()
        {
            return await _dbContext.Set<ProductImage>()
                .ToListAsync();
        }

        // Додати нове зображення продукту
        public async Task AddAsync(ProductImage productImage)
        {
            await _dbContext.Set<ProductImage>().AddAsync(productImage);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуюче зображення продукту
        public async Task UpdateAsync(ProductImage productImage)
        {
            _dbContext.Set<ProductImage>().Update(productImage);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити зображення продукту за ID
        public async Task DeleteAsync(Guid id)
        {
            var productImage = await GetByIdAsync(id);
            if (productImage != null)
            {
                _dbContext.Set<ProductImage>().Remove(productImage);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує зображення продукту за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<ProductImage>().AnyAsync(pi => pi.Id == id);
        }
    }
}