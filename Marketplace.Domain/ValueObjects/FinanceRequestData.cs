using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public class FinanceRequestData
{
    public string BankAccount { get; private set; }
    public string BankName { get; private set; }
    public string BankCode { get; private set; }
    public string TaxId { get; private set; }
    public string PaymentDetails { get; private set; }

    private FinanceRequestData() { } // Для EF Core

    public FinanceRequestData(
        string bankAccount,
        string bankName,
        string bankCode,
        string taxId,
        string paymentDetails)
    {
        ValidateData(bankAccount, bankName, bankCode, taxId);

        BankAccount = bankAccount;
        BankName = bankName;
        BankCode = bankCode;
        TaxId = taxId;
        PaymentDetails = paymentDetails ?? string.Empty;
    }

    private void ValidateData(
        string bankAccount,
        string bankName,
        string bankCode,
        string taxId)
    {
        if (string.IsNullOrWhiteSpace(bankAccount))
            throw new DomainException("Номер банківського рахунку не може бути пустим.");
        if (bankAccount.Length > 50)
            throw new DomainException("Номер банківського рахунку не може перевищувати 50 символів.");

        if (string.IsNullOrWhiteSpace(bankName))
            throw new DomainException("Назва банку не може бути пустою.");
        if (bankName.Length > 100)
            throw new DomainException("Назва банку не може перевищувати 100 символів.");

        if (string.IsNullOrWhiteSpace(bankCode))
            throw new DomainException("Код банку не може бути пустим.");
        if (bankCode.Length > 20)
            throw new DomainException("Код банку не може перевищувати 20 символів.");

        if (string.IsNullOrWhiteSpace(taxId))
            throw new DomainException("Податковий номер не може бути пустим.");
        if (taxId.Length > 20)
            throw new DomainException("Податковий номер не може перевищувати 20 символів.");

        if (!string.IsNullOrEmpty(PaymentDetails) && PaymentDetails.Length > 500)
            throw new DomainException("Деталі оплати не можуть перевищувати 500 символів.");
    }

    public override bool Equals(object obj)
    {
        if (obj is not FinanceRequestData other) return false;
        return BankAccount == other.BankAccount && TaxId == other.TaxId;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(BankAccount, TaxId);
    }
}
