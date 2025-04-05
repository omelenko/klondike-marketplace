using Marketplace.Domain.Entities;
namespace Marketplace.Application.Responses;

public class PaymentResponse
{
    public Guid Id { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public string AmountCurrency { get; set; }
    public string AmountAmount { get; set; }
    public PaymentStatus Status { get; set; }
    public PaymentResponse() { }
    public PaymentResponse(Guid id, PaymentMethod paymentMethod, string amountCurrency, string amountAmount, PaymentStatus status)
    {
        Id = id;
        PaymentMethod = paymentMethod;
        AmountCurrency = amountCurrency;
        AmountAmount = amountAmount;
        Status = status;
    }
}