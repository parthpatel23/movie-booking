/*
    Movie Booking - database schema (SQL Server 2016+)
    Creates MovieBookingDB and its tables. Safe to re-run: it drops and recreates the tables.

    sqlcmd -S . -E -C -i database/schema.sql
*/
IF DB_ID(N'MovieBookingDB') IS NULL
    CREATE DATABASE MovieBookingDB;
GO

USE MovieBookingDB;
GO

DROP TABLE IF EXISTS dbo.Tickets;
DROP TABLE IF EXISTS dbo.ShowTimes;
DROP TABLE IF EXISTS dbo.Movies;
DROP TABLE IF EXISTS dbo.Users;
GO

CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) CONSTRAINT PK_Users PRIMARY KEY,
    Name         NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(256) NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
    PasswordHash NVARCHAR(200) NOT NULL,          -- pbkdf2-sha256$iterations$salt$hash
    CreatedAt    DATETIME2(0)  NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSDATETIME()
);

CREATE TABLE dbo.Movies (
    Id              INT IDENTITY(1,1) CONSTRAINT PK_Movies PRIMARY KEY,
    Title           NVARCHAR(100) NOT NULL,
    Genre           NVARCHAR(50)  NOT NULL,
    Rating          NVARCHAR(10)  NOT NULL,          -- U, UA, A
    DurationMinutes INT           NOT NULL CONSTRAINT CK_Movies_Duration CHECK (DurationMinutes > 0),
    Price           DECIMAL(8,2)  NOT NULL CONSTRAINT CK_Movies_Price CHECK (Price >= 0),
    Synopsis        NVARCHAR(400) NOT NULL,
    Poster          NVARCHAR(200) NOT NULL           -- file name inside Content/posters
);

CREATE TABLE dbo.ShowTimes (
    Id             INT IDENTITY(1,1) CONSTRAINT PK_ShowTimes PRIMARY KEY,
    MovieId        INT          NOT NULL CONSTRAINT FK_ShowTimes_Movies REFERENCES dbo.Movies(Id),
    ShowDateTime   DATETIME2(0) NOT NULL,
    Screen         NVARCHAR(20) NOT NULL,
    TotalSeats     INT          NOT NULL CONSTRAINT CK_ShowTimes_Total CHECK (TotalSeats > 0),
    AvailableSeats INT          NOT NULL,
    CONSTRAINT CK_ShowTimes_Available CHECK (AvailableSeats BETWEEN 0 AND TotalSeats)
);
CREATE INDEX IX_ShowTimes_Movie_Time ON dbo.ShowTimes (MovieId, ShowDateTime);

CREATE TABLE dbo.Tickets (
    Id         INT IDENTITY(1,1) CONSTRAINT PK_Tickets PRIMARY KEY,
    UserId     INT           NOT NULL CONSTRAINT FK_Tickets_Users REFERENCES dbo.Users(Id),
    ShowTimeId INT           NOT NULL CONSTRAINT FK_Tickets_ShowTimes REFERENCES dbo.ShowTimes(Id),
    Seats      INT           NOT NULL CONSTRAINT CK_Tickets_Seats CHECK (Seats BETWEEN 1 AND 10),
    TotalPrice DECIMAL(10,2) NOT NULL CONSTRAINT CK_Tickets_Total CHECK (TotalPrice >= 0),
    BookedAt   DATETIME2(0)  NOT NULL CONSTRAINT DF_Tickets_BookedAt DEFAULT SYSDATETIME()
);
CREATE INDEX IX_Tickets_User ON dbo.Tickets (UserId);
GO
