using System;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class MyTickets : Page
    {
        protected int BookedId;
        protected int UpcomingCount, PastCount;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            int userId = Auth.CurrentUserId(Context);
            int.TryParse(Request.QueryString["booked"], out BookedId);

            const string sql = @"
                SELECT t.Id, t.Seats, t.TotalPrice, t.BookedAt,
                       s.ShowDateTime, s.Screen, m.Title, m.Poster, m.Rating, m.DurationMinutes,
                       CAST(CASE WHEN s.ShowDateTime < SYSDATETIME() THEN 1 ELSE 0 END AS bit) AS IsPast
                FROM dbo.Tickets t
                JOIN dbo.ShowTimes s ON s.Id = t.ShowTimeId
                JOIN dbo.Movies m ON m.Id = s.MovieId
                WHERE t.UserId = @UserId
                ORDER BY s.ShowDateTime";

            var table = new DataTable();
            using (SqlConnection con = Db.Open())
            using (var da = new SqlDataAdapter(sql, con))
            {
                // Only this user's tickets: the id comes from the signed auth cookie, never from the URL.
                da.SelectCommand.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                da.Fill(table);
            }

            var upcoming = new DataView(table, "IsPast = false", "ShowDateTime ASC", DataViewRowState.CurrentRows);
            var past = new DataView(table, "IsPast = true", "ShowDateTime DESC", DataViewRowState.CurrentRows);
            UpcomingCount = upcoming.Count;
            PastCount = past.Count;

            rptUpcoming.DataSource = upcoming;
            rptUpcoming.DataBind();
            rptPast.DataSource = past;
            rptPast.DataBind();

            phUpcoming.Visible = UpcomingCount > 0;
            phPast.Visible = PastCount > 0;
            phEmpty.Visible = table.Rows.Count == 0;

            if (BookedId > 0 && table.Select("Id = " + BookedId).Length > 0)
            {
                lblMsg.Text = "Booking confirmed. Enjoy the show!";
                lblMsg.Visible = true;
            }
        }

        /// <summary>Builds one ticket. Every value from the database is HTML-encoded.</summary>
        protected string RenderTicket(DataRowView t)
        {
            Func<object, string> enc = v => HttpUtility.HtmlEncode(Convert.ToString(v));
            int id = Convert.ToInt32(t["Id"]);
            int seats = Convert.ToInt32(t["Seats"]);
            bool past = (bool)t["IsPast"];
            string css = "ticket" + (past ? " past" : "") + (id == BookedId ? " new" : "");

            return
                "<article class=\"" + css + "\">" +
                  "<div class=\"ticket-main\">" +
                    "<img class=\"ticket-poster\" src=\"" + enc(Format.PosterUrl(this, t["Poster"])) + "\" alt=\"\" width=\"96\" height=\"144\" loading=\"lazy\" />" +
                    "<div class=\"ticket-info\">" +
                      "<span class=\"countdown" + (past ? "" : " live") + "\">" + enc(Format.Countdown(t["ShowDateTime"])) + "</span>" +
                      "<h3>" + enc(t["Title"]) + "</h3>" +
                      "<p class=\"when\">" + enc(Format.FriendlyDateTime(t["ShowDateTime"])) + "</p>" +
                      "<dl class=\"facts\">" +
                        "<div><dt>Screen</dt><dd>" + enc(t["Screen"]) + "</dd></div>" +
                        "<div><dt>Seats</dt><dd>" + seats + "</dd></div>" +
                        "<div><dt>Paid</dt><dd>" + enc(Format.Money(t["TotalPrice"])) + "</dd></div>" +
                      "</dl>" +
                    "</div>" +
                  "</div>" +
                  "<div class=\"ticket-stub\">" +
                    "<span class=\"stub-label\">Ticket</span>" +
                    "<span class=\"ticket-no\">#" + id.ToString("D5") + "</span>" +
                    "<span class=\"barcode\" aria-hidden=\"true\"></span>" +
                    "<span class=\"stub-booked\">Booked " + enc(Format.FriendlyDay(t["BookedAt"])) + "</span>" +
                  "</div>" +
                "</article>";
        }
    }
}
