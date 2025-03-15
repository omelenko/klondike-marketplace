using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly DbContext _dbContext;

        public ProductRepository(DbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // Отримати продукт за ID
        public async Task<Product?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Set<Product>()
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        // Отримати всі продукти
        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            return await _dbContext.Set<Product>()
                .ToListAsync();
        }

        // Додати новий продукт
        public async Task AddAsync(Product product)
        {
            await _dbContext.Set<Product>().AddAsync(product);
            await _dbContext.SaveChangesAsync();
        }

        // Оновити існуючий продукт
        public async Task UpdateAsync(Product product)
        {
            _dbContext.Set<Product>().Update(product);
            await _dbContext.SaveChangesAsync();
        }

        // Видалити продукт за ID
        public async Task DeleteAsync(Guid id)
        {
            var product = await GetByIdAsync(id);
            if (product != null)
            {
                _dbContext.Set<Product>().Remove(product);
                await _dbContext.SaveChangesAsync();
            }
        }

        // Перевірити, чи існує продукт за ID
        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _dbContext.Set<Product>().AnyAsync(p => p.Id == id);
        }
    }
}