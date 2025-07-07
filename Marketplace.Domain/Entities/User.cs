using Marketplace.Domain.Exceptions;
using Marketplace.Domain.ValueObjects;

namespace Marketplace.Domain.Entities;
public enum Role
{
    Buyer,
    Seller,
    SellerOwner,
    Moderator,
    Admin
}

public enum Gender
{
    None,
    Male,
    Female
}

public enum Language
{
    None,
    Ukrainian,
    English,
    Russian
}
public class User : IEntity
{
    public Guid Id { get; set; }
    public string Username { get; set; }
    public Email Email { get; set; }
    public Password Password { get; set; }
    public DateTime? Birthday { get; set; }
    public Role Role { get; set; }
    public Phone? Phone { get; set; }
    public Gender? Gender { get; set; }
    public Language? Language { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? AvatarUrl { get; set; }
    public DateTime? LastSeenAt { get; set; }
    public string? EmailConfirmationToken { get; set; }
    public string? PasswordResetToken { get; set; }
    public DateTime? EmailConfirmedAt { get; set; }
    public bool EmailConfirmed { get; set; }
    public bool IsApproved { get; set; }
    public DateTime? ApprovedAt { get; set; }
    public Guid? ApprovedByUserId { get; set; }
    public User ApprovedByUser { get; set; }

    // Відстеження відвідувань категорій для рекомендацій
    public Dictionary<Guid, int> CategoryVisits { get; set; } = new Dictionary<Guid, int>();
    public DateTime? LastCategoryVisitsReset { get; set; }

    public User() { }

    public User(
        string username,
        Email email,
        Password password,
        Role role,
        Phone? phone = null,
        Gender? gender = null,
        Language? language = null,
        string? firstName = null,
        string? lastName = null
        )
    {
        Id = Guid.NewGuid();
        Username = username ?? throw new ArgumentNullException(nameof(username));
        Email = email ?? throw new ArgumentNullException(nameof(email));
        Password = password;
        Birthday = null;
        Role = role;
        Phone = phone;
        Gender = gender;
        Language = language;
        FirstName = firstName;
        LastName = lastName;
        EmailConfirmed = false;
        IsApproved = false;
        ApprovedByUserId = null;
    }

    public void Update(
            string? username,
            Email? email,
            Password? password,
            DateTime? birthday,
            Role? role,
            Phone? phone,
            Gender? gender,
            Language? language,
            string? firstName,
            string? lastName,
            string? avatarUrl,
            DateTime? lastSeenAt,
            string? emailConfirmationToken,
            string? passwordResetToken,
            DateTime? emailConfirmedAt
        )
    {
        if (username != null) UpdateUsername(username);
        if (email != null) UpdateEmail(email);
        if (password != null) UpdatePassword(password);
        if (birthday != null) UpdateBirthday(birthday.Value);
        if (role != null) UpdateRole((Role)role);
        if (phone != null) UpdatePhone(phone);
        if (gender != null) UpdateGender(gender.Value);
        if (language != null) UpdateLanguage(language.Value);
        if (firstName != null) UpdateFirstName(firstName);
        if (lastName != null) UpdateLastName(lastName);
        if (avatarUrl != null) UpdateAvatarUrl(avatarUrl);
        if (lastSeenAt != null) UpdateLastSeenAt(lastSeenAt.Value);
        if (emailConfirmationToken != null) EmailConfirmationToken = emailConfirmationToken;
        if (passwordResetToken != null) PasswordResetToken = passwordResetToken;
        if (emailConfirmedAt != null) EmailConfirmedAt = emailConfirmedAt;
    }

    public void UpdateUsername(string username)
    {
        if (string.IsNullOrWhiteSpace(username)) throw new ArgumentNullException(nameof(username));
        if (username.Length > 100) throw new ArgumentException("Ім'я не має перевищувати 100 символів.", nameof(username));
        Username = username;
    }

    public void UpdateRole(Role role)
    {
        Role = role;
    }

    public void UpdatePassword(Password password)
    {
        Password = password;
    }

    public void UpdateEmail(Email email)
    {
        Email = email;
    }

    public void UpdateBirthday(DateTime birthday)
    {
        if (birthday > DateTime.UtcNow) throw new DomainException("Дата народження не може бути в майбутньому!");
        Birthday = birthday;
    }

    public void UpdateLastSeenAt(DateTime lastSeenAt)
    {
        if (lastSeenAt > DateTime.UtcNow) throw new DomainException("Останній вхід користувача не може бути в майбутньому!");
        LastSeenAt = lastSeenAt;
    }

    public void UpdatePhone(Phone? phone)
    {
        Phone = phone;
    }

    public void UpdateGender(Gender gender)
    {
        Gender = gender;
    }

    public void UpdateLanguage(Language language)
    {
        Language = language;
    }

    public void UpdateFirstName(string firstName)
    {
        if (firstName != null && firstName.Length > 50)
            throw new ArgumentException("Ім'я не має перевищувати 50 символів.", nameof(firstName));
        FirstName = firstName;
    }

    public void UpdateLastName(string lastName)
    {
        if (lastName != null && lastName.Length > 50)
            throw new ArgumentException("Прізвище не має перевищувати 50 символів.", nameof(lastName));
        LastName = lastName;
    }

    public void ConfirmEmail()
    {
        EmailConfirmed = true;
        EmailConfirmedAt = DateTime.UtcNow;
    }

    public void Approve(Guid approvedById)
    {
        IsApproved = true;
        ApprovedAt = DateTime.UtcNow;
        ApprovedByUserId = approvedById;
    }

    /// <summary>
    /// Додає відвідування категорії для рекомендацій
    /// </summary>
    /// <param name="categoryId">ID категорії</param>
    public void AddCategoryVisit(Guid categoryId)
    {
        // Перевіряємо, чи потрібно скинути статистику (щомісяця)
        CheckAndResetCategoryVisitsIfNeeded();

        // Додаємо або збільшуємо лічильник відвідувань
        if (CategoryVisits.ContainsKey(categoryId))
        {
            CategoryVisits[categoryId]++;
        }
        else
        {
            CategoryVisits[categoryId] = 1;
        }
    }

    /// <summary>
    /// Перевіряє та скидає статистику відвідувань категорій, якщо минув місяць
    /// </summary>
    public void CheckAndResetCategoryVisitsIfNeeded()
    {
        var now = DateTime.UtcNow;

        // Якщо це перший раз або минув місяць з останнього скидання
        if (!LastCategoryVisitsReset.HasValue ||
            now.Month != LastCategoryVisitsReset.Value.Month ||
            now.Year != LastCategoryVisitsReset.Value.Year)
        {
            CategoryVisits.Clear();
            LastCategoryVisitsReset = now;
        }
    }

    /// <summary>
    /// Отримує топ категорій за кількістю відвідувань
    /// </summary>
    /// <param name="limit">Максимальна кількість категорій</param>
    /// <returns>Список ID категорій, відсортованих за кількістю відвідувань</returns>
    public List<Guid> GetTopVisitedCategories(int limit = 5)
    {
        CheckAndResetCategoryVisitsIfNeeded();

        return CategoryVisits
            .OrderByDescending(kvp => kvp.Value)
            .Take(limit)
            .Select(kvp => kvp.Key)
            .ToList();
    }

    /// <summary>
    /// Отримує кількість відвідувань конкретної категорії
    /// </summary>
    /// <param name="categoryId">ID категорії</param>
    /// <returns>Кількість відвідувань</returns>
    public int GetCategoryVisitCount(Guid categoryId)
    {
        CheckAndResetCategoryVisitsIfNeeded();
        return CategoryVisits.ContainsKey(categoryId) ? CategoryVisits[categoryId] : 0;
    }

    public void UpdateAvatarUrl(string? avatarUrl)
    {
        AvatarUrl = avatarUrl;
    }
}
