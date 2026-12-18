using System.Configuration;
using System.Data.SqlClient;

namespace MovieBooking.Helpers
{
    /// <summary>Opens connections using the "MovieBooking" connection string in Web.config.</summary>
    public static class Db
    {
        public static SqlConnection Open()
        {
            var con = new SqlConnection(ConfigurationManager.ConnectionStrings["MovieBooking"].ConnectionString);
            con.Open();
            return con;
        }
    }
}
