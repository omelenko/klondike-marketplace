﻿using AutoMapper;
using Marketplace.Application.Responses;
using Marketplace.Domain.Entities;

namespace Marketplace.Application.Mappings;

public class CompanyFinanceMappingProfile : Profile
{
    public CompanyFinanceMappingProfile()
    {
        // Мапінг для отримання фінансових налаштувань компанії (CompanyFinance -> CompanyFinanceResponse)
        CreateMap<CompanyFinance, CompanyFinanceResponse>();
    }
}
