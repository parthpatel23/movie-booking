using System;
using System.Web;
using System.Web.Security;

namespace MovieBooking.Helpers
{
    /// <summary>
    /// Forms-authentication sign-in. The user id is the ticket name and the display name rides
    /// in the encrypted ticket's UserData, so no server session is needed.
    /// </summary>
    public static class Auth
    {
        public static void SignIn(HttpContext ctx, int userId, string displayName)
        {
            var ticket = new FormsAuthenticationTicket(
                1,
                userId.ToString(),
                DateTime.Now,
                DateTime.Now.Add(FormsAuthentication.Timeout),
                false,
                displayName ?? string.Empty,
                FormsAuthentication.FormsCookiePath);

            var cookie = new HttpCookie(FormsAuthentication.FormsCookieName, FormsAuthentication.Encrypt(ticket))
            {
                HttpOnly = true,
                Secure = FormsAuthentication.RequireSSL,
                Path = FormsAuthentication.FormsCookiePath,
                SameSite = SameSiteMode.Lax
            };
            ctx.Response.Cookies.Add(cookie);
        }

        public static void SignOut()
        {
            FormsAuthentication.SignOut();
        }

        public static int CurrentUserId(HttpContext ctx)
        {
            int id;
            if (ctx.User != null && ctx.User.Identity.IsAuthenticated && int.TryParse(ctx.User.Identity.Name, out id))
                return id;
            return 0;
        }

        public static string CurrentUserName(HttpContext ctx)
        {
            var identity = ctx.User?.Identity as FormsIdentity;
            return identity?.Ticket.UserData ?? string.Empty;
        }
    }
}
