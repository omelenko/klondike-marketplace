using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Marketplace.Domain.Entities;
public class CompanyUser
{
    // Many to Many Entity extra field IsOwner!!!
    public Guid CompanyId { get; private set; }
    public Company Company { get; private set; }
    public Guid UserId { get; private set; }
    public User User { get; private set; }
    public bool IsOwner { get; private set; }

    private CompanyUser() { }

    public CompanyUser(
        Guid companyId, 
        Guid userId, 
        bool isOwner
        )
    {
        if (companyId == Guid.Empty)
            throw new ArgumentNullException(nameof(companyId));
        if (userId == Guid.Empty)
            throw new ArgumentNullException(nameof(userId));
        //не впевнений в валідації

        CompanyId = companyId;
        UserId = userId;
        IsOwner = isOwner;
    }
}
