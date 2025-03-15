using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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
    public Guid Id { get; private set; }
    public Guid CompanyId { get; private set; }
    public Chat Company { get; private set; }
    public TimeSpan OpenTime { get; private set; }
    public TimeSpan CloseTime { get; private set; }
    public bool IsClosed { get; private set; }
    public Day Day { get; private set; }
    private CompanySchedule() { }
    public CompanySchedule(
        Guid companyId,
        TimeSpan openTime,
        TimeSpan closeTime,
        bool isClosed,
        Day day
        )
    {
        if (companyId == Guid.Empty)
            throw new ArgumentNullException(nameof(companyId));
        //не впевнений в валідації

        Id = Guid.NewGuid();
        CompanyId = companyId;
        OpenTime = openTime;
        CloseTime = closeTime;
        IsClosed = isClosed;
        Day = day;
    }
}
