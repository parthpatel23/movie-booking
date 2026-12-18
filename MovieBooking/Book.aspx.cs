using System;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI;
using System.Web.UI.WebControls;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class Book : Page
    {
        protected const int MaxSeats = 10;

        private int _movieId;
        protected string PosterUrl = string.Empty;
        protected string PricePerSeat = "0";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["movieId"], out _movieId) || !LoadMovie())
            {
                Response.Redirect("~/Movies.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (!IsPostBack)
            {
                for (int i = 1; i <= MaxSeats; i++) ddlSeats.Items.Add(new ListItem(i.ToString(), i.ToString()));
                LoadShows();
            }
        }

        private bool LoadMovie()
        {
            using (SqlConnection con = Db.Open())
            using (var cmd = new SqlCommand(
                "SELECT Title, Genre, Rating, DurationMinutes, Price, Synopsis, Poster FROM dbo.Movies WHERE Id = @Id", con))
            {
                cmd.Parameters.Add("@Id", SqlDbType.Int).Value = _movieId;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return false;

                    decimal price = r.GetDecimal(4);
                    litTitle.Text = r.GetString(0);
                    litRating.Text = r.GetString(2);
                    litMeta.Text = r.GetString(1) + " · " + Format.Duration(r.GetInt32(3)) + " · " + Format.Money(price) + " per seat";
                    litSynopsis.Text = r.GetString(5);
                    PosterUrl = Format.PosterUrl(this, r.GetString(6));
                    PricePerSeat = price.ToString(CultureInfo.InvariantCulture);
                    litTotal.Text = Format.Money(price);
                    Title = r.GetString(0) + " · Movie Booking";
                    return true;
                }
            }
        }

        private void LoadShows()
        {
            ddlShows.Items.Clear();
            using (SqlConnection con = Db.Open())
            using (var cmd = new SqlCommand(@"
                SELECT Id, ShowDateTime, Screen, AvailableSeats
                FROM dbo.ShowTimes
                WHERE MovieId = @MovieId AND ShowDateTime > SYSDATETIME() AND AvailableSeats > 0
                ORDER BY ShowDateTime", con))
            {
                cmd.Parameters.Add("@MovieId", SqlDbType.Int).Value = _movieId;
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string text = Format.ShowTime(r.GetDateTime(1)) + " · " + r.GetString(2) + " · " + r.GetInt32(3) + " seats left";
                        ddlShows.Items.Add(new ListItem(text, r.GetInt32(0).ToString()));
                    }
                }
            }

            bool any = ddlShows.Items.Count > 0;
            pnlForm.Visible = any;
            phNoShows.Visible = !any;
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            int showId, seats;
            if (!int.TryParse(ddlShows.SelectedValue, out showId))
            {
                ShowError("Pick a show.");
                return;
            }
            if (!int.TryParse(ddlSeats.SelectedValue, out seats) || seats < 1 || seats > MaxSeats)
            {
                ShowError("Pick between 1 and " + MaxSeats + " seats.");
                return;
            }

            int userId = Auth.CurrentUserId(Context);
            if (userId == 0)
            {
                Response.Redirect("~/Login.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            int ticketId;
            using (SqlConnection con = Db.Open())
            using (SqlTransaction tx = con.BeginTransaction())
            {
                // Reserve the seats in one statement: it only succeeds if the show belongs to this
                // movie, hasn't started, and still has enough seats. Two people can't take the same seats.
                decimal? price;
                using (var reserve = new SqlCommand(@"
                    UPDATE s SET AvailableSeats = s.AvailableSeats - @Seats
                    OUTPUT m.Price
                    FROM dbo.ShowTimes s
                    JOIN dbo.Movies m ON m.Id = s.MovieId
                    WHERE s.Id = @ShowId AND s.MovieId = @MovieId
                      AND s.ShowDateTime > SYSDATETIME() AND s.AvailableSeats >= @Seats", con, tx))
                {
                    reserve.Parameters.Add("@Seats", SqlDbType.Int).Value = seats;
                    reserve.Parameters.Add("@ShowId", SqlDbType.Int).Value = showId;
                    reserve.Parameters.Add("@MovieId", SqlDbType.Int).Value = _movieId;
                    object result = reserve.ExecuteScalar();
                    price = result == null || result == DBNull.Value ? (decimal?)null : Convert.ToDecimal(result);
                }

                if (price == null)
                {
                    tx.Rollback();
                    ShowError("Sorry, that show doesn't have " + seats + " free seat" + (seats == 1 ? "" : "s") + " any more. Pick another show or fewer seats.");
                    LoadShows();
                    return;
                }

                using (var insert = new SqlCommand(@"
                    INSERT INTO dbo.Tickets (UserId, ShowTimeId, Seats, TotalPrice)
                    OUTPUT INSERTED.Id
                    VALUES (@UserId, @ShowId, @Seats, @Total)", con, tx))
                {
                    insert.Parameters.Add("@UserId", SqlDbType.Int).Value = userId;
                    insert.Parameters.Add("@ShowId", SqlDbType.Int).Value = showId;
                    insert.Parameters.Add("@Seats", SqlDbType.Int).Value = seats;
                    var total = insert.Parameters.Add("@Total", SqlDbType.Decimal);
                    total.Precision = 10;
                    total.Scale = 2;
                    total.Value = price.Value * seats;
                    ticketId = (int)insert.ExecuteScalar();
                }

                tx.Commit();
            }

            // Post/Redirect/Get: refreshing the tickets page can't book twice.
            Response.Redirect("~/MyTickets.aspx?booked=" + ticketId, false);
            Context.ApplicationInstance.CompleteRequest();
        }

        private void ShowError(string text)
        {
            lblMsg.Text = Server.HtmlEncode(text);
            lblMsg.Visible = true;
        }
    }
}
