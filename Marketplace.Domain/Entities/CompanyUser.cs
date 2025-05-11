namespace Marketplace.Domain.Entities;

public class CompanyUser
{
    private bool _isOwner;
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public Guid UserId { get; set; }
    public User User { get; set; }
    public bool IsOwner
    {
        get => _isOwner;
        set => Update(value);
    }

    private CompanyUser() { } // Для EF Core

    public CompanyUser(
        Guid companyId,
        Guid userId,
        bool isOwner)
    {
        ValidateCreation(companyId, userId);

        Id = Guid.NewGuid();
        CompanyId = companyId;
        UserId = userId;
        IsOwner = isOwner;
    }

    public void Update(
        bool? isOwner = null)
    {
        if (isOwner != null) UpdateIsOwner((bool)isOwner);
    }
    public void UpdateIsOwner(bool isOwner)
    {
        _isOwner = isOwner;
    }

    private void ValidateCreation(Guid companyId, Guid userId)
    {
        if (companyId == Guid.Empty) throw new ArgumentNullException(nameof(companyId), "Ідентифікатор компанії не може бути порожнім.");
        if (userId == Guid.Empty) throw new ArgumentNullException(nameof(userId), "Ідентифікатор користувача не може бути порожнім.");
    }
}