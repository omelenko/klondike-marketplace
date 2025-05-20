﻿namespace Marketplace.Application.Responses;

public class CompanyFinanceResponse
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public string BankAccount { get; set; }
    public string BankName { get; set; }
    public string BankCode { get; set; }
    public string TaxId { get; set; }
    public string PaymentDetails { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
