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
    private TimeSpan _openTime;
    private TimeSpan _closeTime;
    private bool _isClosed;
    private Day _day;
    public Guid Id { get; set; }
    public Guid CompanyId { get; set; }
    public Company Company { get; set; }
    public TimeSpan OpenTime
    {
        get => _openTime;
        set => UpdateOpenTime(value);
    }
    public TimeSpan CloseTime
    {
        get => _closeTime;
        set => UpdateCloseTime(value);
    }
    public bool IsClosed
    {
        get => _isClosed;
        set => UpdateIsClosed(value);
    }
    public Day Day
    {
        get => _day;
        set => UpdateDay(value);
    }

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
        _openTime = openTime;
    }

    public void UpdateCloseTime(TimeSpan closeTime)
    {
        if (closeTime <= OpenTime) throw new DomainException("Час закриття не може бути меншим за час відкриття.");
        _closeTime = closeTime;
    }

    public void UpdateIsClosed(bool isClosed)
    {
        _isClosed = isClosed;
    }

    public void UpdateDay(Day day)
    {
        _day = day;
    }

    private void ValidateCreation(Guid companyId, TimeSpan openTime, TimeSpan closeTime, bool isClosed)
    {
        if (companyId == Guid.Empty) throw new ArgumentNullException(nameof(companyId));
        if (!isClosed && openTime >= closeTime) throw new ArgumentException("Час відкриття має бути раніше, ніж час закриття, якщо компанія відкрита.");
    }
}
