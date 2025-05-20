﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.SellerRequest;

public class GetUserSellerRequestQueryHandler : IRequestHandler<GetUserSellerRequestQuery, SellerRequestResponse>
{
    private readonly ISellerRequestRepository _repository;
    private readonly IMapper _mapper;

    public GetUserSellerRequestQueryHandler(ISellerRequestRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<SellerRequestResponse> Handle(GetUserSellerRequestQuery request, CancellationToken cancellationToken)
    {
        // Отримуємо запит за ID
        var sellerRequest = await _repository.GetByIdAsync(
            request.RequestId, 
            cancellationToken,
            new Expression<Func<Domain.Entities.SellerRequest, object>>[] {
                sr => sr.Company
            });
        
        // Перевіряємо, чи запит існує і належить вказаному користувачу
        if (sellerRequest == null || sellerRequest.UserId != request.UserId)
            return null;

        return _mapper.Map<SellerRequestResponse>(sellerRequest);
    }
}
