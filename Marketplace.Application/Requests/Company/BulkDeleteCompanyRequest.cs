﻿namespace Marketplace.Application.Requests.Company;

public class BulkDeleteCompanyRequest
{
    public List<Guid> Ids { get; set; } = new List<Guid>();
}
