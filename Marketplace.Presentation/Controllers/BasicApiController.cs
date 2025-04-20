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
}
