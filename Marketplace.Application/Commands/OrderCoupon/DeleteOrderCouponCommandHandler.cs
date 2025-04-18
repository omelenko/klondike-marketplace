using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.OrderCoupon;

public class DeleteOrderCouponCommandHandler : IRequestHandler<DeleteOrderCouponCommand, bool>
{
    private readonly IOrderCouponRepository _repository;

    public DeleteOrderCouponCommandHandler(IOrderCouponRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteOrderCouponCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


