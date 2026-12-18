using System;
using System.Web;
using System.Web.Security;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class SiteMaster : MasterPage
    {
        // Anti-CSRF: every postback must carry a ViewState tied to a random per-browser cookie
        // and to the signed-in user, so a form posted from another site is rejected.
        private const string AntiXsrfTokenKey = "__AntiXsrfToken";
        private const string AntiXsrfUserNameKey = "__AntiXsrfUserName";
        private string _antiXsrfTokenValue;

        protected void Page_Init(object sender, EventArgs e)
        {
            HttpCookie requestCookie = Request.Cookies[AntiXsrfTokenKey];
            Guid parsed;
            if (requestCookie != null && Guid.TryParse(requestCookie.Value, out parsed))
            {
                _antiXsrfTokenValue = requestCookie.Value;
            }
            else
            {
                _antiXsrfTokenValue = Guid.NewGuid().ToString("N");
                Response.Cookies.Set(new HttpCookie(AntiXsrfTokenKey, _antiXsrfTokenValue)
                {
                    HttpOnly = true,
                    Secure = FormsAuthentication.RequireSSL && Request.IsSecureConnection,
                    SameSite = SameSiteMode.Lax
                });
            }

            Page.ViewStateUserKey = _antiXsrfTokenValue;
            Page.PreLoad += Master_Page_PreLoad;
        }

        private void Master_Page_PreLoad(object sender, EventArgs e)
        {
            string user = Context.User?.Identity?.Name ?? string.Empty;
            if (!IsPostBack)
            {
                ViewState[AntiXsrfTokenKey] = Page.ViewStateUserKey;
                ViewState[AntiXsrfUserNameKey] = user;
            }
            else if ((string)ViewState[AntiXsrfTokenKey] != _antiXsrfTokenValue
                     || (string)ViewState[AntiXsrfUserNameKey] != user)
            {
                throw new HttpException(400, "Anti-forgery validation failed.");
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            bool signedIn = Context.User != null && Context.User.Identity.IsAuthenticated;
            phUser.Visible = signedIn;
            phGuest.Visible = !signedIn;
            if (signedIn) litUserName.Text = Auth.CurrentUserName(Context);
        }

        /// <summary>"is-active" when the current page is one of the given pages.</summary>
        protected string NavClass(params string[] pages)
        {
            string current = System.IO.Path.GetFileName(Request.Path);
            if (current.Length == 0) current = "Movies.aspx";   // site root shows the movies page
            foreach (string p in pages)
                if (string.Equals(p, current, StringComparison.OrdinalIgnoreCase)) return "is-active";
            return string.Empty;
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Auth.SignOut();
            Response.Redirect("~/Login.aspx?loggedout=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
