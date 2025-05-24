namespace Marketplace.Domain.Entities;

public enum RequestStatus
{
    Pending,
    Approved,
    Rejected
}

public class SellerRequest : IEntity
{
    private string _additionInformation;
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public string AdditionalInformation
    {
        get => _additionInformation;
        set => UpdateAdditionalInfo(value);
    }
    public RequestStatus Status { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUser { get; set; }
    public DateTime? RejectedAt { get; set; }
    public Guid? RejectedByUser { get; set; }
    public string? RejectionReason { get; set; }
    public DateTime CreatedAt { get; set; }

    SellerRequest() { }

    public SellerRequest(Guid userId, Guid companyId, string additionalInfo)
    {
        ValidateCreation(userId, companyId, additionalInfo);

        Id = Guid.NewGuid();
        UserId = userId;
        CompanyId = companyId;
        AdditionalInformation = additionalInfo;
        Status = RequestStatus.Pending;
        CreatedAt = DateTime.UtcNow;
        ApprovedAt = null;
        ApprovedByUser = null;
        RejectedAt = null;
        RejectedByUser = null;
    }

    public void Approve(Guid userId)
    {
        if (Status == RequestStatus.Approved)
            return;

        Status = RequestStatus.Approved;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUser = userId;

        // Скидаємо дані про відхилення, якщо запит був раніше відхилений
        RejectedAt = null;
        RejectedByUser = null;
    }

    public void Reject(Guid userId)
    {
        if (Status == RequestStatus.Rejected)
            return;

        Status = RequestStatus.Rejected;
        RejectedAt = DateTime.UtcNow;
        RejectedByUser = userId;
        RejectionReason = null;

        // Скидаємо дані про схвалення, якщо запит був раніше схвалений
        ApprovedAt = null;
        ApprovedByUser = null;
    }

    public void Reject(Guid userId, string? reason)
    {
        if (Status == RequestStatus.Rejected)
            return;

        Status = RequestStatus.Rejected;
        RejectedAt = DateTime.UtcNow;
        RejectedByUser = userId;
        RejectionReason = reason;

        // Скидаємо дані про схвалення, якщо запит був раніше схвалений
        ApprovedAt = null;
        ApprovedByUser = null;
    }

    public void ValidateCreation(
        Guid userId,
        Guid companyId,
        string additionalInfo)
    {
        if (userId == Guid.Empty) throw new ArgumentException("Поле користувача не може бути пустим.");
        if (companyId == Guid.Empty) throw new ArgumentException("Поле компанії не може бути пустим.");
        if (string.IsNullOrWhiteSpace(additionalInfo)) throw new ArgumentNullException(nameof(additionalInfo));
        if (additionalInfo.Length > 500) throw new ArgumentException("Додаткова інформація не має перевищувати 500 символів.", nameof(additionalInfo));
    }

    public void UpdateStatus(RequestStatus status)
    {
        Status = status;
    }

    public void UpdateAdditionalInfo(string additionalInfo)
    {
        if (string.IsNullOrWhiteSpace(additionalInfo)) throw new ArgumentNullException(nameof(additionalInfo));
        if (additionalInfo.Length > 500) throw new ArgumentException("Додаткова інформація не має перевищувати 500 символів.", nameof(additionalInfo));
        _additionInformation = additionalInfo;
    }

    public void Update(
        RequestStatus? status = null,
        string? additionalInfo = null
        )
    {
        if (status != null) UpdateStatus(status.Value);
        if (additionalInfo != null) UpdateAdditionalInfo(additionalInfo);
    }
}
