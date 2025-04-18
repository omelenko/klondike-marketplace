using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public class UpdateCouponCommandHandler : IRequestHandler<UpdateCouponCommand, Unit>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

    public UpdateCouponCommandHandler(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Unit> Handle(UpdateCouponCommand command, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(command.Id, cancellationToken);
        if (item == null)
            throw new InvalidOperationException($"Coupon with ID {command.Id} not found.");

        item.Update(
            code: command.Code,
            discount: command.Discount,
            discountType: command.DiscountType,
            usageLimit: command.UsageLimit,
            expiresAt: command.ExpiresAt
        );

        // Викликаємо метод Update із доменної моделі
        //item.Update(
        //    name: command.Name,
        //    slug: command.Slug != null ? new Slug(command.Slug) : null,
        //    description: command.Description,
        //    image: command.Image != null ? new Url(command.Image) : null,
        //    parentId: command.ParentId,
        //    metaTitle: command.MetaTitle,
        //    metaDescription: command.MetaDescription,
        //    metaImage: command.MetaImage != null ? new Url(command.MetaImage) : null
        //);

        await _repository.UpdateAsync(item, cancellationToken);
        return Unit.Value;
    }
}

