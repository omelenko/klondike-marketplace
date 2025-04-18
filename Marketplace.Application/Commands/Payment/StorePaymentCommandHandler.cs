using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Payment;

public class StorePaymentCommandHandler : IRequestHandler<StorePaymentCommand, Guid>
{
    private readonly IPaymentRepository _repository;
    private readonly IMapper _mapper;

    public StorePaymentCommandHandler(IPaymentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StorePaymentCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Payment>(request);
        await _repository.AddAsync(item, cancellationToken);
        return item.Id;
    }
}

