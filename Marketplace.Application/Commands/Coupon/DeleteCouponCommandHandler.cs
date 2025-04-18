using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public class DeleteCouponCommandHandler : IRequestHandler<DeleteCouponCommand, bool>
{
    private readonly ICouponRepository _repository;

    public DeleteCouponCommandHandler(ICouponRepository repository)
    {
        _repository = repository;
    }

    public async Task<bool> Handle(DeleteCouponCommand request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(request.Id, cancellationToken);
        if (item == null)
            return false;

        await _repository.DeleteAsync(item.Id, cancellationToken);
        return true;
    }
}


