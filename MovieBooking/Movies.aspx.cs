using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class Movies : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            const string sql = @"
                SELECT m.Id, m.Title, m.Genre, m.Rating, m.DurationMinutes, m.Price, m.Synopsis, m.Poster,
                       (SELECT COUNT(*) FROM dbo.ShowTimes s
                         WHERE s.MovieId = m.Id AND s.ShowDateTime > SYSDATETIME() AND s.AvailableSeats > 0) AS UpcomingShows
                FROM dbo.Movies m
                ORDER BY m.Title";

            var table = new DataTable();
            using (SqlConnection con = Db.Open())
            using (var da = new SqlDataAdapter(sql, con))
            {
                da.Fill(table);
            }

            rptMovies.DataSource = table.DefaultView;
            rptMovies.DataBind();
            phEmpty.Visible = table.Rows.Count == 0;
        }

        protected string PosterUrl(object file) => Format.PosterUrl(this, file);
        protected string Duration(object minutes) => Format.Duration(minutes);
        protected string Money(object amount) => Format.Money(amount);
    }
}
