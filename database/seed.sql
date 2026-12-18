/*
    Movie Booking - sample data
    Six fictional movies, shows for the next 7 days (counted from today), and one demo account:
        Email:    demo@example.com
        Password: DemoPass123
    Re-run any time to reset the data and move the shows forward to the coming week.

    sqlcmd -S . -E -C -i database/seed.sql
*/
USE MovieBookingDB;
GO
SET NOCOUNT ON;

DELETE FROM dbo.Tickets;
DELETE FROM dbo.ShowTimes;
DELETE FROM dbo.Movies;
DELETE FROM dbo.Users;
-- Restart ids at 1. A table that never had rows already starts at 1, so only reseed used ones.
IF (SELECT last_value FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.Tickets'))   IS NOT NULL DBCC CHECKIDENT ('dbo.Tickets',   RESEED, 0) WITH NO_INFOMSGS;
IF (SELECT last_value FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.ShowTimes')) IS NOT NULL DBCC CHECKIDENT ('dbo.ShowTimes', RESEED, 0) WITH NO_INFOMSGS;
IF (SELECT last_value FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.Movies'))    IS NOT NULL DBCC CHECKIDENT ('dbo.Movies',    RESEED, 0) WITH NO_INFOMSGS;
IF (SELECT last_value FROM sys.identity_columns WHERE object_id = OBJECT_ID('dbo.Users'))     IS NOT NULL DBCC CHECKIDENT ('dbo.Users',     RESEED, 0) WITH NO_INFOMSGS;

INSERT INTO dbo.Users (Name, Email, PasswordHash) VALUES
(N'Demo User', N'demo@example.com',
 N'pbkdf2-sha256$100000$gAnhnIWdwghRdwOJx9Gnew==$G6Je9GEfhqNQpHSCZw0IUD0b8OYpX0BkDMTqVM19JNg=');

INSERT INTO dbo.Movies (Title, Genre, Rating, DurationMinutes, Price, Synopsis, Poster) VALUES
(N'Neon Harbor',      N'Sci-fi thriller', N'UA', 128, 220.00,
 N'A dock engineer finds a signal hidden in the city''s tide lights and has one night to decode it before the harbor goes dark.', N'neon-harbor.jpg'),
(N'The Last Monsoon', N'Drama',           N'U',  142, 180.00,
 N'Three generations of a farming family wait for the rain that decides whether they stay on the land or leave it.', N'last-monsoon.jpg'),
(N'Paper Kites',      N'Animation',       N'U',   96, 150.00,
 N'Two kids build a kite big enough to carry a letter across the river to a friend who moved away.', N'paper-kites.jpg'),
(N'Static Hearts',    N'Romance',         N'UA', 118, 180.00,
 N'Two late-night radio hosts on rival stations fall for each other one call-in show at a time.', N'static-hearts.jpg'),
(N'Iron Orchard',     N'Action',          N'UA', 135, 250.00,
 N'A retired stunt driver takes one last job: getting a convoy of rare seeds across a border before sunrise.', N'iron-orchard.jpg'),
(N'Midnight Ledger',  N'Mystery',         N'A',  124, 200.00,
 N'An auditor finds one wrong number in a family firm''s books, and everyone at the dinner table has a reason to hide it.', N'midnight-ledger.jpg');

-- Shows for the next 7 days. Each movie gets three slots a day on its own screen.
;WITH Days AS (
    SELECT d FROM (VALUES (0),(1),(2),(3),(4),(5),(6)) v(d)
), Slots AS (
    SELECT s, t FROM (VALUES (1, CAST('13:15' AS time)), (2, CAST('17:30' AS time)), (3, CAST('21:00' AS time))) v(s, t)
)
INSERT INTO dbo.ShowTimes (MovieId, ShowDateTime, Screen, TotalSeats, AvailableSeats)
SELECT m.Id,
       DATEADD(MINUTE, DATEPART(HOUR, Slots.t) * 60 + DATEPART(MINUTE, Slots.t) + (m.Id % 3) * 15,
           CAST(DATEADD(DAY, Days.d, CAST(SYSDATETIME() AS date)) AS datetime2(0))),
       N'Screen ' + CAST((m.Id - 1) % 4 + 1 AS nvarchar(2)),
       60,
       60 - ((m.Id * 7 + Days.d * 5 + Slots.s * 11) % 38)
FROM dbo.Movies m
CROSS JOIN Days
CROSS JOIN Slots;

-- One show is nearly full and one is sold out, so the "seats left" logic has something to show.
;WITH NextShow AS (
    SELECT TOP (1) AvailableSeats FROM dbo.ShowTimes
    WHERE MovieId = 5 AND ShowDateTime > SYSDATETIME() ORDER BY ShowDateTime
)
UPDATE NextShow SET AvailableSeats = 2;

;WITH LastShow AS (
    SELECT TOP (1) AvailableSeats FROM dbo.ShowTimes
    WHERE MovieId = 3 ORDER BY ShowDateTime DESC
)
UPDATE LastShow SET AvailableSeats = 0;

SELECT (SELECT COUNT(*) FROM dbo.Movies) AS Movies,
       (SELECT COUNT(*) FROM dbo.ShowTimes) AS Shows,
       (SELECT COUNT(*) FROM dbo.Users) AS Users;
GO
