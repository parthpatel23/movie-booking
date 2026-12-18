using System;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class Register : Page
    {
        private static readonly Regex EmailPattern =
            new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && User.Identity.IsAuthenticated)
            {
                Response.Redirect("~/Movies.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
            }
        }

        protected void btnRegister_Click(object sender, EventArgs e)
        {
            string name = (txtName.Text ?? string.Empty).Trim();
            string email = (txtEmail.Text ?? string.Empty).Trim();
            string password = txtPassword.Text ?? string.Empty;
            string confirm = txtConfirm.Text ?? string.Empty;

            string error = null;
            if (name.Length == 0 || name.Length > 100) error = "Enter your name (up to 100 characters).";
            else if (email.Length > 256 || !EmailPattern.IsMatch(email)) error = "Enter a valid email address.";
            else if (password.Length < 8 || password.Length > 128) error = "Password must be 8 to 128 characters.";
            else if (password != confirm) error = "The two passwords don't match.";

            if (error != null)
            {
                ShowError(error);
                return;
            }

            try
            {
                using (SqlConnection con = Db.Open())
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Users (Name, Email, PasswordHash) VALUES (@Name, @Email, @Hash)", con))
                {
                    cmd.Parameters.Add("@Name", SqlDbType.NVarChar, 100).Value = name;
                    cmd.Parameters.Add("@Email", SqlDbType.NVarChar, 256).Value = email;
                    cmd.Parameters.Add("@Hash", SqlDbType.NVarChar, 200).Value = PasswordHasher.Hash(password);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                ShowError("An account with that email already exists. Try logging in.");
                return;
            }

            Response.Redirect("~/Login.aspx?registered=1", false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowError(string text)
        {
            lblMsg.Text = Server.HtmlEncode(text);
            lblMsg.Visible = true;
        }
    }
}
