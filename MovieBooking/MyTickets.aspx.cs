using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class MyTickets : Page
    {
        protected int BookedId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int userId = Auth.CurrentUserId(Context);
            int.TryParse(Request.QueryString["booked"], out BookedId);

            const string sql = @"
                SELECT t.Id, t.Seats, t.TotalPrice, t.BookedAt,
                       s.ShowDateTime, s.Screen, m.Title, m.Poster,
                       CAST(CASE WHEN s.ShowDateTime < SYSDATETIME() THEN 1 ELSE 0 END AS bit) AS IsPast
                FROM dbo.Tickets t
                JOIN dbo.ShowTimes s ON s.Id = t.ShowTimeId
                JOIN dbo.Movies m ON m.Id = s.MovieId
                WHERE t.UserId = @UserId
                ORDER BY CASE WHEN s.ShowDateTime < SYSDATETIME() THEN 1 ELSE 0 END, s.ShowDateTime";

            var table = new DataTable();
            using (SqlConnection con = Db.Open())
            using (var da = new SqlDataAdapter(sql, con))
            {
                // Only this user's tickets: the id comes from the signed auth cookie, never from the URL.
                da.SelectCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                da.Fill(table);
            }

            rptTickets.DataSource = table.DefaultView;
            rptTickets.DataBind();
            phEmpty.Visible = table.Rows.Count == 0;

            if (BookedId > 0 && table.Select("Id = " + BookedId).Length > 0)
            {
                lblMsg.Text = "Booking confirmed. Enjoy the show!";
                lblMsg.Visible = true;
            }
        }

        protected string PosterUrl(object file) => Format.PosterUrl(this, file);
        protected string ShowTime(object value) => Format.ShowTime(value);
        protected string Money(object amount) => Format.Money(amount);
    }
}
