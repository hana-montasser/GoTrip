using System.Security.Claims;

namespace GoTrip.Helpers
{
    // Reads the logged-in user id from the login cookie.
    public static class AuthHelper
    {
        public static int? GetUserId(HttpContext http)
        {
            if (http.User == null || http.User.Identity == null || !http.User.Identity.IsAuthenticated)
            {
                return null;
            }

            var value = http.User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(value, out var id))
            {
                return id;
            }

            return null;
        }
    }
}
