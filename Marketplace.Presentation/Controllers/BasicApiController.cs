using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Marketplace.Presentation.Controllers;

public class BasicApiController : ControllerBase
{
    protected Guid? GetCurrentUserId()
    {
        var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out var userGuid))
        {
            return null;
        }
        return userGuid;
    }

    protected bool IsAdmin()
    {
        return User.IsInRole("Admin");
    }

    protected bool IsModerator()
    {
        return User.IsInRole("Moderator") || IsAdmin();
    }

    protected bool IsSeller()
    {
        return User.IsInRole("Seller") || IsSellerOwner() || IsModerator();
    }

    protected bool IsSellerOwner()
    {
        return User.IsInRole("SellerOwner") || IsModerator();
    }

    protected bool IsBuyer()
    {
        return User.IsInRole("Buyer") || IsSeller();
    }
}
