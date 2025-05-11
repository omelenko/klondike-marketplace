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
    public DateTime ApprovedAt { get; set; }
    public Guid ApprovedByUser { get; set; }
    public DateTime RejectedAt { get; set; }
    public Guid RejectedByUser { get; set; }
    public DateTime CreatedAt { get; set; }

    SellerRequest() { }

    SellerRequest(Guid userId, Guid companyId, string additionalInfo, RequestStatus status)
    {
        ValidateCreation(userId, companyId, additionalInfo);

        Id = Guid.NewGuid();
        UserId = userId;
        CompanyId = companyId;
        AdditionalInformation = additionalInfo;
        Status = RequestStatus.Pending;
        CreatedAt = DateTime.Now;
    }

    public void Approve(Guid userId)
    {
        Status = RequestStatus.Approved;
        ApprovedAt = DateTime.Now;
        ApprovedByUser = userId;
    }

    public void Reject(Guid userId)
    {
        Status = RequestStatus.Rejected;
        RejectedAt = DateTime.Now;
        RejectedByUser = userId;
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
