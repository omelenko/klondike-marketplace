using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.Payment;

public class GetAllPaymentQueryHandler : IRequestHandler<GetAllPaymentQuery, List<PaymentResponse>>
{
    private readonly IPaymentRepository _repository;
    private readonly IMapper _mapper;

    public GetAllPaymentQueryHandler(IPaymentRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<List<PaymentResponse>> Handle(GetAllPaymentQuery request, CancellationToken cancellationToken)
    {
        var items = await _repository.GetAllAsync();
        return _mapper.Map<List<PaymentResponse>>(items);
    }
}
