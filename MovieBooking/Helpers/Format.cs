using System;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace MovieBooking.Helpers
{
    /// <summary>Small display helpers shared by the pages.</summary>
    public static class Format
    {
        public static string Duration(object minutes)
        {
            int m = Convert.ToInt32(minutes);
            return m >= 60 ? string.Format("{0}h {1:00}m", m / 60, m % 60) : m + "m";
        }

        public static string Money(object amount)
        {
            return Convert.ToDecimal(amount).ToString("C0", CultureInfo.CurrentCulture);
        }

        public static string ShowTime(object value)
        {
            return Convert.ToDateTime(value).ToString("ddd d MMM, h:mm tt", CultureInfo.CurrentCulture);
        }

        /// <summary>Only plain file names inside Content/posters are allowed.</summary>
        public static string PosterUrl(Control page, object file)
        {
            string name = Path.GetFileName(Convert.ToString(file) ?? string.Empty);
            if (name.Length == 0) name = "placeholder.svg";
            return page.ResolveUrl("~/Content/posters/" + name);
        }
    }
}
