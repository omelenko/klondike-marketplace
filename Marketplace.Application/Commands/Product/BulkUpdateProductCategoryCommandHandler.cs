using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class BulkUpdateProductCategoryCommandHandler : IRequestHandler<BulkUpdateProductCategoryCommand, int>
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public BulkUpdateProductCategoryCommandHandler(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public async Task<int> Handle(BulkUpdateProductCategoryCommand request, CancellationToken cancellationToken)
    {
        // Перевіряємо чи існує цільова категорія
        var targetCategory = await _categoryRepository.GetByIdAsync(request.ToCategoryId, cancellationToken);
        if (targetCategory == null)
        {
            throw new InvalidOperationException($"Цільова категорія з ID {request.ToCategoryId} не знайдена.");
        }

        // Перевіряємо чи існує вихідна категорія
        var sourceCategory = await _categoryRepository.GetByIdAsync(request.FromCategoryId, cancellationToken);
        if (sourceCategory == null)
        {
            throw new InvalidOperationException($"Вихідна категорія з ID {request.FromCategoryId} не знайдена.");
        }

        // Використовуємо оптимізований метод для масового оновлення
        var updatedCount = await _productRepository.BulkUpdateCategoryAsync(request.FromCategoryId, request.ToCategoryId, cancellationToken);

        return updatedCount;
    }
}
