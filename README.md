# Movie Booking

A movie ticket booking web app built with **ASP.NET Web Forms (C#)** and **SQL Server**.
Sign up, browse what's showing, pick a show and number of seats, and see all your tickets in one place.

![Movies page](screenshots/movies.png)

## Features

- **Accounts** – sign up and log in; passwords are hashed, never stored as plain text
- **Now showing** – a "next up" banner, genre filters, and poster cards with rating, running time, next show and price
- **Booking** – pick a day, then a show time (screen and seats left), then 1–10 seats, with a live booking summary
- **Seat safety** – seats are reserved in a single SQL statement, so two people can't book the same last seats
- **My tickets** – ticket-style cards with a countdown ("Starts in 2 hrs"), split into upcoming and past
- **Responsive** – works on phones as well as desktops

## Screenshots

| Booking | My tickets |
|---|---|
| ![Booking](screenshots/book.png) | ![My tickets](screenshots/tickets.png) |

| Sign up | Mobile |
|---|---|
| ![Sign up](screenshots/register.png) | ![Mobile booking](screenshots/mobile-book.png) |

## Security

- **Passwords** – salted PBKDF2-SHA256 (100,000 iterations), compared in constant time; failed logins are slowed down and give the same message for unknown emails and wrong passwords
- **Sign-in** – encrypted, HttpOnly, SameSite forms-authentication cookie; server sessions are turned off
- **CSRF** – every postback's ViewState is tied to a per-browser token and the signed-in user, so forms can't be replayed from another site or account
- **SQL injection** – every query uses typed parameters
- **XSS** – all user and database text is HTML-encoded; a strict Content-Security-Policy allows no inline scripts
- **Booking rules on the server** – the show must belong to the movie, must not have started and must have enough seats; the total is worked out on the server, and ticket lists only show the signed-in user's tickets
- **Hardening** – `X-Frame-Options`, `nosniff`, `Referrer-Policy`, no version headers, friendly error page for visitors, and source files under `Helpers/` are not served

## Tech Stack

| Layer | Technology |
|---|---|
| Web | ASP.NET Web Forms, .NET Framework 4.8, C# |
| Database | SQL Server (ADO.NET, `System.Data.SqlClient`) |
| UI | Master page, Repeater controls, hand-written CSS, a little vanilla JavaScript |
| Server | IIS Express / IIS |

## Getting Started

### Requirements

- Windows with **Visual Studio 2022** (workload: *ASP.NET and web development*)
- **SQL Server** 2016 or newer (Express or LocalDB is fine)

### 1. Create the database

```powershell
sqlcmd -S . -E -C -i database\schema.sql
sqlcmd -S . -E -C -i database\seed.sql
```

`seed.sql` adds six sample movies with shows for the next 7 days and a demo account. Run it again any time to reset the data and move the shows forward.

If your SQL Server instance isn't the default one, change `Data Source` in `MovieBooking/Web.config`, for example `.\SQLEXPRESS` or `(localdb)\MSSQLLocalDB`.

### 2. Run the app

Open `MovieBooking.sln` in Visual Studio and press **F5**. NuGet packages restore automatically.

Or from a Developer PowerShell:

```powershell
msbuild MovieBooking.sln -t:Restore,Build -p:Configuration=Release -p:RestorePackagesConfig=true
& "C:\Program Files\IIS Express\iisexpress.exe" /path:"$PWD\MovieBooking" /port:8082
```

Then open http://localhost:8082.

### Demo login

| Email | Password |
|---|---|
| demo@example.com | DemoPass123 |

## Project Structure

```
movie-booking/
├── MovieBooking.sln
├── database/
│   ├── schema.sql          # tables, keys and checks
│   └── seed.sql            # sample movies, shows and demo account
├── MovieBooking/
│   ├── Site.Master         # layout, navigation, anti-CSRF check
│   ├── Login.aspx          # log in
│   ├── Register.aspx       # sign up
│   ├── Movies.aspx         # now showing
│   ├── Book.aspx           # pick a show and seats
│   ├── MyTickets.aspx      # your bookings
│   ├── Helpers/            # Db, Auth, PasswordHasher, Format
│   ├── Content/            # site.css, app.js, posters/
│   └── Web.config          # auth, security headers, connection string
└── screenshots/
```

The movie titles and posters are made up for this demo.

## Author

**Parth Patel** — Full-Stack Developer
Portfolio: https://parthpatel23.github.io · GitHub: [@parthpatel23](https://github.com/parthpatel23)
