using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Linq;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    /// <summary>One day's shows on the booking page.</summary>
    public class ShowDay
    {
        public int Index { get; set; }
        public string Label { get; set; }
        public string Date { get; set; }
        public string TabName { get; set; }
        public string DayNumber { get; set; }
        public string Month { get; set; }
        public List<ShowSlot> Shows { get; set; }
    }

    /// <summary>One show time chip on the booking page.</summary>
    public class ShowSlot
    {
        public int Id { get; set; }
        public string Time { get; set; }
        public string Screen { get; set; }
        public int Left { get; set; }
        public string Summary { get; set; }
        public bool Selected { get; set; }
    }

    public partial class Book : Page
    {
        protected const int MaxSeats = 10;

        private int _movieId;
        protected string PosterUrl = string.Empty;
        protected string MovieTitle, MovieRating, MovieMeta, MovieSynopsis;
        protected string PricePerSeat = "0", PriceLabel, TotalLabel;
        protected int SelectedSeats = 2;
        private decimal _price;
        private int _selectedShowId;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!int.TryParse(Request.QueryString["movieId"], out _movieId) || !LoadMovie())
            {
                Response.Redirect("~/Movies.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }

            if (IsPostBack)
            {
                // Keep the visitor's choices if the page is shown again with an error.
                int.TryParse(Request.Form["show"], out _selectedShowId);
                int seats;
                if (int.TryParse(Request.Form["seats"], out seats) && seats >= 1 && seats <= MaxSeats) SelectedSeats = seats;
            }
            else
            {
                LoadShows();
            }
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            TotalLabel = Format.Money(_price * SelectedSeats);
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

                    _price = r.GetDecimal(4);
                    MovieTitle = r.GetString(0);
                    MovieRating = r.GetString(2);
                    MovieMeta = r.GetString(1) + " · " + Format.Duration(r.GetInt32(3));
                    MovieSynopsis = r.GetString(5);
                    PosterUrl = Format.PosterUrl(this, r.GetString(6));
                    PricePerSeat = _price.ToString(CultureInfo.InvariantCulture);
                    PriceLabel = Format.Money(_price);
                    Title = MovieTitle + " · Movie Booking";
                    return true;
                }
            }
        }

        private void LoadShows()
        {
            var slots = new List<KeyValuePair<DateTime, ShowSlot>>();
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
                        DateTime when = r.GetDateTime(1);
                        slots.Add(new KeyValuePair<DateTime, ShowSlot>(when, new ShowSlot
                        {
                            Id = r.GetInt32(0),
                            Time = Format.Time(when),
                            Screen = r.GetString(2),
                            Left = r.GetInt32(3),
                            Summary = Format.FriendlyDateTime(when) + " · " + r.GetString(2)
                        }));
                    }
                }
            }

            if (slots.Count > 0)
            {
                ShowSlot selected = slots.Select(s => s.Value).FirstOrDefault(s => s.Id == _selectedShowId)
                                    ?? slots[0].Value;
                selected.Selected = true;
            }

            var india = CultureInfo.GetCultureInfo("en-IN");
            List<ShowDay> days = slots
                .GroupBy(s => s.Key.Date)
                .Select((g, i) => new ShowDay
                {
                    Index = i,
                    Label = Format.FriendlyDay(g.Key),
                    Date = g.Key.ToString("ddd d MMM", india),
                    TabName = g.Key == DateTime.Today ? "Today" : g.Key.ToString("ddd", india),
                    DayNumber = g.Key.Day.ToString(),
                    Month = g.Key.ToString("MMM", india),
                    Shows = g.Select(s => s.Value).ToList()
                })
                .ToList();
            rptDays.DataSource = days;
            rptDays.DataBind();
            rptDayTabs.DataSource = days;
            rptDayTabs.DataBind();

            phBooking.Visible = slots.Count > 0;
            phNoShows.Visible = slots.Count == 0;
        }

        protected void btnBook_Click(object sender, EventArgs e)
        {
            int showId, seats;
            if (!int.TryParse(Request.Form["show"], out showId))
            {
                ShowError("Pick a show.");
                return;
            }
            if (!int.TryParse(Request.Form["seats"], out seats) || seats < 1 || seats > MaxSeats)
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
            LoadShows();   // fresh seat counts, keeping the visitor's choices
        }
    }
}
