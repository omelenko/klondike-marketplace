using AutoMapper;
using Marketplace.Domain.Repositories;
using Marketplace.Domain.ValueObjects;
using MediatR;

namespace Marketplace.Application.Commands.Product;

public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
{
    private readonly IProductRepository _repository;
    private readonly IMapper _mapper;

    public UpdateProductCommandHandler(IProductRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateProductCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            return false;

        // Перевіряємо, чи продукт належить продавцю, якщо SellerId вказано
        if (command.SellerId.HasValue && item.CompanyId != command.SellerId.Value)
        {
            throw new UnauthorizedAccessException($"Продавець з ID {command.SellerId} не має доступу до цього продукту.");
        }

        item.Update(
            name: command.Name,
            slug: command.Slug != null ? new Slug(command.Slug) : null,
            description: command.Description,
            priceCurrency: command.PriceCurrency != null ? (Currency)Enum.Parse(typeof(Currency), command.PriceCurrency) : null,
            priceAmount: command.PriceAmount != null ? decimal.Parse(command.PriceAmount) : null,
            stock: command.Stock,
            categoryId: command.CategoryId,
            attributes: command.Attributes,
            metaTitle: command.MetaTitle,
            metaDescription: command.MetaDescription,
            metaImage: command.MetaImage != null ? new Url(command.MetaImage) : null
        );

        await _repository.UpdateAsync(item, cancellationToken);
        return true;
    }
}

