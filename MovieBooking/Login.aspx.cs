using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class Login : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            if (User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Movies.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (Request.QueryString["registered"] == "1") ShowMessage("Account created. You can log in now.", true);
            else if (Request.QueryString["loggedout"] == "1") ShowMessage("You have been logged out.", true);
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;   // passwords are never trimmed

            if (email.Length == 0 || password.Length == 0)
            {
                ShowMessage("Enter your email and password.", false);
                return;
            }

            int userId = 0;
            string name = null, hash = null;

            using (SqlConnection con = Db.Open())
            using (var cmd = new SqlCommand("SELECT Id, Name, PasswordHash FROM dbo.Users WHERE Email = @Email", con))
            {
                cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        userId = r.GetInt32(0);
                        name = r.GetString(1);
                        hash = r.GetString(2);
                    }
                }
            }

            bool ok;
            if (hash == null)
            {
                PasswordHasher.BurnTime(password);
                ok = false;
            }
            else
            {
                ok = PasswordHasher.Verify(password, hash);
            }

            if (!ok)
            {
                Thread.Sleep(500);   // slow down password guessing
                ShowMessage("Invalid email or password.", false);
                return;
            }

            Auth.SignIn(Context, userId, name);
            Response.Redirect("~/Movies.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowMessage(string text, bool success)
        {
            lblMsg.Text = Server.HtmlEncode(text);
            lblMsg.CssClass = success ? "alert alert-ok" : "alert alert-error";
            lblMsg.Visible = true;
        }
    }
}
