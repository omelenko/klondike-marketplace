﻿using Marketplace.Application.Responses.Admin;
using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using MediatR;
using System.Linq.Expressions;

namespace Marketplace.Application.Queries.Admin;

public class GetAdminPendingSellerRequestsQueryHandler : IRequestHandler<GetAdminPendingSellerRequestsQuery, List<AdminSellerRequestResponse>>
{
    private readonly ISellerRequestRepository _sellerRequestRepository;

    public GetAdminPendingSellerRequestsQueryHandler(ISellerRequestRepository sellerRequestRepository)
    {
        _sellerRequestRepository = sellerRequestRepository;
    }

    public async Task<List<AdminSellerRequestResponse>> Handle(GetAdminPendingSellerRequestsQuery request, CancellationToken cancellationToken)
    {
        // Get pending seller requests
        var requests = await _sellerRequestRepository.GetAllAsync(
            filter: sr => sr.Status == Domain.Entities.RequestStatus.Pending,
            orderBy: "CreatedAt",
            descending: true,
            page: 1,
            pageSize: request.Limit,
            cancellationToken: cancellationToken,
            includes: new Expression<Func<Domain.Entities.SellerRequest, object>>[]
            {
                sr => sr.User
            });

        // Map to response
        var result = requests.Select(sr => new AdminSellerRequestResponse
        {
            Id = sr.Id,
            UserName = sr.User?.Username ?? "Unknown",
            CompanyName = GetCompanyNameFromJson(sr.CompanyRequestData),
            AdditionalInformation = sr.AdditionalInformation,
            CreatedAt = sr.CreatedAt
        }).ToList();

        return result;
    }

    private string GetCompanyNameFromJson(Domain.ValueObjects.CompanyRequestData companyRequestData)
    {
        try
        {
            return companyRequestData?.Name ?? "Unknown";
        }
        catch
        {
            return "Unknown";
        }
    }
}
