using System.Security.Claims;

namespace TatumBank.Api.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        private const string SubjectClaim = "Sub";
        public static Guid? GetAdminId(this ClaimsPrincipal user)
        {
            var idText = user.FindFirst(SubjectClaim)?.Value;
            return Guid.TryParse(idText, out var id) ? id : null;
        }
        public static Guid? GetCustomerId(this ClaimsPrincipal user)
        {
            var idText = user.FindFirst(SubjectClaim)?.Value
                      ?? user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.TryParse(idText, out var id) ? id : null;
        }
    }
}
