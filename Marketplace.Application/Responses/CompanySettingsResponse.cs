﻿namespace Marketplace.Application.Responses;

public class CompanySettingsResponse
{
    public Guid CompanyId { get; set; }
    public string ContactEmail { get; set; }
    public string ContactPhone { get; set; }
    public string AddressRegion { get; set; }
    public string AddressStreet { get; set; }
    public string AddressCity { get; set; }
    public string AddressPostalCode { get; set; }
    public string MetaTitle { get; set; }
    public string MetaDescription { get; set; }
    public string MetaImage { get; set; }
}
