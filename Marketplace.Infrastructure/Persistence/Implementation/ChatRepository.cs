using Marketplace.Domain.Entities;
using Marketplace.Domain.Repositories;
using Marketplace.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Marketplace.Infrastructure.Persistence.Implementation;

public class ChatRepository : Repository<Chat>, IChatRepository
{
    public ChatRepository(MarketplaceDbContext context) : base(context)
    {
    }
}
