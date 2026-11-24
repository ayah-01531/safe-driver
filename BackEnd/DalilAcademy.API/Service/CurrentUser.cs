using SafeDrive.Core.Interfaces;
using System.Security.Claims;

namespace SafeDrive.API.Service
{
        public class CurrentUser(IHttpContextAccessor httpContextAccessor) : ICurrentUser
        {
            private ClaimsPrincipal? User => httpContextAccessor.HttpContext?.User;

            public int? Id
            {
                get
                {
                    // Supports both standard NameIdentifier and raw JWT "sub" claim
                    var value = User?.FindFirstValue(ClaimTypes.NameIdentifier)
                             ?? User?.FindFirstValue("sub");

                    return int.TryParse(value, out var id) ? id : null;
                }
            }

            public string? Role => User?.FindFirstValue(ClaimTypes.Role);

            public bool IsAuthenticated => User?.Identity?.IsAuthenticated ?? false;
        }
}
