using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class Notification : IEntity
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public string Title { get; private set; }
    public bool IsRead { get; private set; }
    public DateTime CreatedAt { get; private set; }
    private Notification() { }
    public Notification(
        Guid userId, 
        string title
        )
    {

        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        //validation

        Id = Guid.NewGuid();
        UserId = userId;
        Title = title;
        IsRead = false;
        CreatedAt = DateTime.Now;
    }

    public void Read()
    {
        IsRead = true;
    }
}
