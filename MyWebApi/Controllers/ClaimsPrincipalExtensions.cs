using System.Security.Claims;

namespace MyWebApi.Controllers
{
    internal static class ClaimsPrincipalExtensions
    {
        // Only for actions marked with [Authorize].
        public static int GetUserId(this ClaimsPrincipal user)
        {
            return int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier)!);
        }
    }
}
