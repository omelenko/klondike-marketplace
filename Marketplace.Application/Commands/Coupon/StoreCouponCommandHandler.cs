using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Coupon;

public class StoreCouponCommandHandler : IRequestHandler<StoreCouponCommand, Guid>
{
    private readonly ICouponRepository _repository;
    private readonly IMapper _mapper;

    public StoreCouponCommandHandler(ICouponRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreCouponCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Coupon>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

