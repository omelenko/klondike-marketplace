using Marketplace.Domain.Entities;
using Marketplace.Domain.Exceptions;

namespace Marketplace.Domain.ValueObjects;

public class ScheduleRequestData
{
    public List<DayScheduleData> DaySchedules { get; private set; }

    private ScheduleRequestData() { } // Для EF Core

    public ScheduleRequestData(List<DayScheduleData> daySchedules)
    {
        ValidateData(daySchedules);
        DaySchedules = daySchedules ?? new List<DayScheduleData>();
    }

    private void ValidateData(List<DayScheduleData> daySchedules)
    {
        if (daySchedules == null || daySchedules.Count == 0)
            throw new DomainException("Розклад роботи не може бути пустим.");

        if (daySchedules.Count != 7)
            throw new DomainException("Розклад повинен містити дані для всіх 7 днів тижня.");

        // Перевіряємо, що всі дні тижня присутні
        var expectedDays = Enum.GetValues<Day>().ToList();
        var providedDays = daySchedules.Select(ds => ds.Day).ToList();
        
        if (!expectedDays.All(day => providedDays.Contains(day)))
            throw new DomainException("Розклад повинен містити дані для всіх днів тижня.");

        // Перевіряємо унікальність днів
        if (providedDays.Count != providedDays.Distinct().Count())
            throw new DomainException("Кожен день тижня може бути вказаний тільки один раз.");
    }

    public override bool Equals(object obj)
    {
        if (obj is not ScheduleRequestData other) return false;
        return DaySchedules.SequenceEqual(other.DaySchedules);
    }

    public override int GetHashCode()
    {
        return DaySchedules.Aggregate(0, (hash, item) => hash ^ item.GetHashCode());
    }
}

public class DayScheduleData
{
    public Day Day { get; private set; }
    public TimeSpan OpenTime { get; private set; }
    public TimeSpan CloseTime { get; private set; }
    public bool IsClosed { get; private set; }

    private DayScheduleData() { } // Для EF Core

    public DayScheduleData(Day day, TimeSpan openTime, TimeSpan closeTime, bool isClosed)
    {
        ValidateData(openTime, closeTime, isClosed);
        
        Day = day;
        OpenTime = openTime;
        CloseTime = closeTime;
        IsClosed = isClosed;
    }

    private void ValidateData(TimeSpan openTime, TimeSpan closeTime, bool isClosed)
    {
        if (!isClosed)
        {
            if (openTime >= closeTime)
                throw new DomainException("Час відкриття повинен бути раніше часу закриття.");
            
            if (openTime < TimeSpan.Zero || openTime >= TimeSpan.FromDays(1))
                throw new DomainException("Некоректний час відкриття.");
            
            if (closeTime <= TimeSpan.Zero || closeTime > TimeSpan.FromDays(1))
                throw new DomainException("Некоректний час закриття.");
        }
    }

    public override bool Equals(object obj)
    {
        if (obj is not DayScheduleData other) return false;
        return Day == other.Day && 
               OpenTime == other.OpenTime && 
               CloseTime == other.CloseTime && 
               IsClosed == other.IsClosed;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Day, OpenTime, CloseTime, IsClosed);
    }
}
