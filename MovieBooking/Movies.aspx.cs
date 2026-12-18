using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using MovieBooking.Helpers;

namespace MovieBooking
{
    public partial class Movies : Page
    {
        protected string HeroPoster, HeroTitle, HeroRating, HeroMeta, HeroSynopsis, HeroLink, HeroNextShow;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            const string sql = @"
                SELECT m.Id, m.Title, m.Genre, m.Rating, m.DurationMinutes, m.Price, m.Synopsis, m.Poster,
                       u.UpcomingShows, u.NextShow
                FROM dbo.Movies m
                OUTER APPLY (
                    SELECT COUNT(*) AS UpcomingShows, MIN(s.ShowDateTime) AS NextShow
                    FROM dbo.ShowTimes s
                    WHERE s.MovieId = m.Id AND s.ShowDateTime > SYSDATETIME() AND s.AvailableSeats > 0
                ) u
                ORDER BY CASE WHEN u.NextShow IS NULL THEN 1 ELSE 0 END, u.NextShow, m.Title";

            var table = new DataTable();
            using (SqlConnection con = Db.Open())
            using (var da = new SqlDataAdapter(sql, con))
            {
                da.Fill(table);
            }

            rptMovies.DataSource = table.DefaultView;
            rptMovies.DataBind();

            rptGenres.DataSource = table.AsEnumerable()
                .Select(r => r.Field<string>("Genre"))
                .Distinct()
                .OrderBy(g => g)
                .ToList();
            rptGenres.DataBind();

            phEmpty.Visible = table.Rows.Count == 0;

            // Feature the movie with the soonest show that still has seats.
            DataRow hero = table.AsEnumerable().FirstOrDefault(r => r["NextShow"] != DBNull.Value);
            if (hero != null)
            {
                HeroPoster = Format.PosterUrl(this, hero["Poster"]);
                HeroTitle = hero.Field<string>("Title");
                HeroRating = hero.Field<string>("Rating");
                HeroMeta = hero.Field<string>("Genre") + " · " + Format.Duration(hero["DurationMinutes"]) + " · " + Format.Money(hero["Price"]) + " per seat";
                HeroSynopsis = hero.Field<string>("Synopsis");
                HeroLink = "Book.aspx?movieId=" + hero.Field<int>("Id");
                HeroNextShow = "Next show " + Format.FriendlyDateTime(hero["NextShow"]);
                phHero.Visible = true;
            }
        }

        protected bool HasShows(DataRowView row) => Convert.ToInt32(row["UpcomingShows"]) > 0;

        protected string NextShow(DataRowView row) =>
            row["NextShow"] == DBNull.Value ? "No shows left" : Format.FriendlyDateTime(row["NextShow"]);

        protected string PosterUrl(object file) => Format.PosterUrl(this, file);
        protected string Duration(object minutes) => Format.Duration(minutes);
        protected string Money(object amount) => Format.Money(amount);
    }
}
