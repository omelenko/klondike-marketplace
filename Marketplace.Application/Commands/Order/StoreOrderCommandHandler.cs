using AutoMapper;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Commands.Order;

public class StoreOrderCommandHandler : IRequestHandler<StoreOrderCommand, Guid>
{
    private readonly IOrderRepository _repository;
    private readonly IPaymentRepository _paymentRepository;
    private readonly IMapper _mapper;

    public StoreOrderCommandHandler(IOrderRepository repository, IPaymentRepository paymentRepository, IMapper mapper)
    {
        _repository = repository;
        _paymentRepository = paymentRepository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(StoreOrderCommand request, CancellationToken cancellationToken)
    {
        var item = _mapper.Map<Domain.Entities.Order>(request);
        await _repository.AddAsync(item, cancellationToken);

        // Автоматично створюємо платіж для замовлення
        var payment = new Domain.Entities.Payment(
            item.Id,
            request.PaymentMethod,
            new Domain.ValueObjects.Money(request.TotalPriceAmount, request.TotalPriceCurrency),
            Domain.Entities.PaymentStatus.Pending
        );

        await _paymentRepository.AddAsync(payment, cancellationToken);

        return item.Id;
    }
}

