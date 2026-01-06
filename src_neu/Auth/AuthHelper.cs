using System.Net;
using MRP.Helpers;

namespace MRP.Auth
{
    public static class AuthHelper
    {
        public static bool TryAuthorize(
            HttpListenerRequest request,
            HttpListenerResponse response,
            out string username)
        {
            username = null!;

            var header = request.Headers["Authorization"];
            if (string.IsNullOrWhiteSpace(header) || !header.StartsWith("Bearer "))
            {
                HttpResponseHelper.Error(response, 401, "Unauthorized");
                return false;
            }

            var token = header.Substring("Bearer ".Length).Trim();

            if (!AuthTokenStore.TryGetUsername(token, out username))
            {
                HttpResponseHelper.Error(response, 401, "Unauthorized");
                return false;
            }

            return true;
        }
    }
}
