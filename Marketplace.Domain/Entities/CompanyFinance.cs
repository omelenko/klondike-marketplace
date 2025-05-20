﻿using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;

public class CompanyFinance : IEntity
{
    private string _bankAccount;
    private string _bankName;
    private string _bankCode;
    private string _taxId;
    private string _paymentDetails;

    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    
    public string BankAccount
    {
        get => _bankAccount;
        set => UpdateBankAccount(value);
    }
    
    public string BankName
    {
        get => _bankName;
        set => UpdateBankName(value);
    }
    
    public string BankCode
    {
        get => _bankCode;
        set => UpdateBankCode(value);
    }
    
    public string TaxId
    {
        get => _taxId;
        set => UpdateTaxId(value);
    }
    
    public string PaymentDetails
    {
        get => _paymentDetails;
        set => UpdatePaymentDetails(value);
    }
    
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    private CompanyFinance() { } // Для EF Core

    public CompanyFinance(
        Guid companyId,
        string bankAccount,
        string bankName,
        string bankCode,
        string taxId,
        string paymentDetails)
    {
        ValidateCreation(companyId, bankAccount, bankName, bankCode, taxId);

        Id = Guid.NewGuid();
        CompanyId = companyId;
        BankAccount = bankAccount;
        BankName = bankName;
        BankCode = bankCode;
        TaxId = taxId;
        PaymentDetails = paymentDetails;
        CreatedAt = DateTime.UtcNow;
        UpdatedAt = null;
    }

    public void Update(
        string? bankAccount = null,
        string? bankName = null,
        string? bankCode = null,
        string? taxId = null,
        string? paymentDetails = null)
    {
        if (bankAccount != null) UpdateBankAccount(bankAccount);
        if (bankName != null) UpdateBankName(bankName);
        if (bankCode != null) UpdateBankCode(bankCode);
        if (taxId != null) UpdateTaxId(taxId);
        if (paymentDetails != null) UpdatePaymentDetails(paymentDetails);
        
        UpdatedAt = DateTime.UtcNow;
    }

    private void UpdateBankAccount(string bankAccount)
    {
        if (string.IsNullOrWhiteSpace(bankAccount))
            throw new ArgumentNullException(nameof(bankAccount), "Номер банківського рахунку не може бути порожнім.");
        
        if (bankAccount.Length > 50)
            throw new ArgumentException("Номер банківського рахунку не може перевищувати 50 символів.", nameof(bankAccount));
        
        _bankAccount = bankAccount;
    }

    private void UpdateBankName(string bankName)
    {
        if (string.IsNullOrWhiteSpace(bankName))
            throw new ArgumentNullException(nameof(bankName), "Назва банку не може бути порожньою.");
        
        if (bankName.Length > 100)
            throw new ArgumentException("Назва банку не може перевищувати 100 символів.", nameof(bankName));
        
        _bankName = bankName;
    }

    private void UpdateBankCode(string bankCode)
    {
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentNullException(nameof(bankCode), "Код банку не може бути порожнім.");
        
        if (bankCode.Length > 20)
            throw new ArgumentException("Код банку не може перевищувати 20 символів.", nameof(bankCode));
        
        _bankCode = bankCode;
    }

    private void UpdateTaxId(string taxId)
    {
        if (string.IsNullOrWhiteSpace(taxId))
            throw new ArgumentNullException(nameof(taxId), "Податковий номер не може бути порожнім.");
        
        if (taxId.Length > 20)
            throw new ArgumentException("Податковий номер не може перевищувати 20 символів.", nameof(taxId));
        
        _taxId = taxId;
    }

    private void UpdatePaymentDetails(string paymentDetails)
    {
        if (paymentDetails != null && paymentDetails.Length > 500)
            throw new ArgumentException("Деталі оплати не можуть перевищувати 500 символів.", nameof(paymentDetails));
        
        _paymentDetails = paymentDetails ?? string.Empty;
    }

    private void ValidateCreation(
        Guid companyId,
        string bankAccount,
        string bankName,
        string bankCode,
        string taxId)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentNullException(nameof(companyId), "Ідентифікатор компанії не може бути порожнім.");
        
        if (string.IsNullOrWhiteSpace(bankAccount))
            throw new ArgumentNullException(nameof(bankAccount), "Номер банківського рахунку не може бути порожнім.");
        
        if (string.IsNullOrWhiteSpace(bankName))
            throw new ArgumentNullException(nameof(bankName), "Назва банку не може бути порожньою.");
        
        if (string.IsNullOrWhiteSpace(bankCode))
            throw new ArgumentNullException(nameof(bankCode), "Код банку не може бути порожнім.");
        
        if (string.IsNullOrWhiteSpace(taxId))
            throw new ArgumentNullException(nameof(taxId), "Податковий номер не може бути порожнім.");
    }
}
