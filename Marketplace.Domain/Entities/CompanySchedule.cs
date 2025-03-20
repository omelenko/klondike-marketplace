using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.Entities;

public enum Day
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
    Friday,
    Saturday,
    Sunday
}

public class CompanySchedule : IEntity
{
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public TimeSpan OpenTime { get; set; }
    public TimeSpan CloseTime { get; set; }
    public bool IsClosed { get; set; }
    public Day Day { get; set; }

    private CompanySchedule() { } // Для EF Core

    public CompanySchedule(
        Guid companyId,
        TimeSpan openTime,
        TimeSpan closeTime,
        bool isClosed,
        Day day)
    {
        ValidateCreation(companyId, openTime, closeTime, isClosed);

        Id = Guid.NewGuid();
        CompanyId = companyId;
        OpenTime = openTime;
        CloseTime = closeTime;
        IsClosed = isClosed;
        Day = day;
    }

    public void Update(
        TimeSpan? openTime = null,
        TimeSpan? closeTime = null,
        bool? isClosed = null,
        Day? day = null)
    {
        if (openTime.HasValue) UpdateOpenTime(openTime.Value);
        if (closeTime.HasValue) UpdateCloseTime(closeTime.Value);
        if (isClosed.HasValue) UpdateIsClosed(isClosed.Value);
        if (day.HasValue) UpdateDay(day.Value);
    }

    public void UpdateOpenTime(TimeSpan openTime)
    {
        if (CloseTime <= openTime) throw new DomainException("Час закриття не може бути меншим за час відкриття.");
        OpenTime = openTime;
    }

    public void UpdateCloseTime(TimeSpan closeTime)
    {
        if (closeTime <= OpenTime) throw new DomainException("Час закриття не може бути меншим за час відкриття.");
        CloseTime = closeTime;
    }

    public void UpdateIsClosed(bool isClosed)
    {
        IsClosed = isClosed;
    }

    public void UpdateDay(Day day)
    {
        Day = day;
    }

    private void ValidateCreation(Guid companyId, TimeSpan openTime, TimeSpan closeTime, bool isClosed)
    {
        if (companyId == Guid.Empty) throw new ArgumentNullException(nameof(companyId));
        if (!isClosed && openTime >= closeTime) throw new ArgumentException("Час відкриття має бути раніше, ніж час закриття, якщо компанія відкрита.");
    }
}
