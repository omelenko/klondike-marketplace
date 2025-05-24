using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetSellerRequestQueryHandler : IRequestHandler<GetSellerRequestQuery, SellerRequestResponse>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IMapper _mapper;

    public GetSellerRequestQueryHandler(ISellerRequestRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SellerRequestResponse> Handle(GetSellerRequestQuery request, CancellationToken cancellationToken)
    {
        var item = await _repository.GetByIdAsync(
            request.Id,
            cancellationToken,
            new System.Linq.Expressions.Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                sr => sr.User,
                sr => sr.Company
            });
        if (item == null)
            return null;

        return _mapper.Map<SellerRequestResponse>(item);
    }
}
