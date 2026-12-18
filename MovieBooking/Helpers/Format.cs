using System;
using System.Globalization;
using System.IO;
using System.Web.UI;

namespace MovieBooking.Helpers
{
    /// <summary>Small display helpers shared by the pages.</summary>
    public static class Format
    {
        private static readonly CultureInfo India = CultureInfo.GetCultureInfo("en-IN");

        public static string Duration(object minutes)
        {
            int m = Convert.ToInt32(minutes);
            return m >= 60 ? string.Format("{0}h {1:00}m", m / 60, m % 60) : m + "m";
        }

        /// <summary>Rupees with Indian digit grouping and no space, e.g. ₹1,250.</summary>
        public static string Money(object amount)
        {
            return "₹" + Convert.ToDecimal(amount).ToString("N0", India);
        }

        public static string Time(object value)
        {
            return Convert.ToDateTime(value).ToString("h:mm tt", India).ToUpperInvariant();
        }

        public static string ShowTime(object value)
        {
            return Convert.ToDateTime(value).ToString("ddd d MMM", India) + ", " + Time(value);
        }

        /// <summary>"Today", "Tomorrow" or e.g. "Sat 20 Dec".</summary>
        public static string FriendlyDay(object value)
        {
            DateTime d = Convert.ToDateTime(value).Date;
            DateTime today = DateTime.Today;
            if (d == today) return "Today";
            if (d == today.AddDays(1)) return "Tomorrow";
            return d.ToString("ddd d MMM", India);
        }

        public static string FriendlyDateTime(object value)
        {
            return FriendlyDay(value) + ", " + Time(value);
        }

        /// <summary>"Starts in 45 min", "Starts in 3 hrs", "Tomorrow" ... or "Watched" for past shows.</summary>
        public static string Countdown(object value)
        {
            TimeSpan left = Convert.ToDateTime(value) - DateTime.Now;
            if (left <= TimeSpan.Zero) return "Watched";
            if (left.TotalMinutes < 60) return "Starts in " + Math.Max(1, (int)left.TotalMinutes) + " min";
            if (Convert.ToDateTime(value).Date == DateTime.Today)
            {
                int h = (int)Math.Round(left.TotalHours);
                return "Starts in " + h + (h == 1 ? " hr" : " hrs");
            }
            int days = (Convert.ToDateTime(value).Date - DateTime.Today).Days;
            return days == 1 ? "Tomorrow" : "In " + days + " days";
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
