-- Capstone starter database script (SQL Server / LocalDB).
-- The app runs the same statements automatically on first start (Services\Database.cs).
-- Keep this file in Git so a teammate or the instructor can build the database by hand.
-- All names below are invented practice data. There are NO user accounts here:
-- users are created from the app ("Create account"), so no password exists in source.

IF DB_ID(N'CapstoneDb') IS NULL
    CREATE DATABASE CapstoneDb;
GO

USE CapstoneDb;
GO

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Salt      VARBINARY(16) NOT NULL,      -- random, different for every user
    Hash      VARBINARY(32) NOT NULL,      -- PBKDF2-SHA256, 600,000 iterations
    CreatedAt DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
GO

IF OBJECT_ID(N'dbo.Students', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.Students (
        StudentId INT IDENTITY(1,1) PRIMARY KEY,
        FullName  NVARCHAR(100) NOT NULL,
        Course    NVARCHAR(20)  NOT NULL,
        CreatedAt DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
    );
    INSERT INTO dbo.Students (FullName, Course) VALUES
        (N'Dela Cruz, Juan', N'BSIT'),
        (N'Maria "Mia" Santos', N'BSCS'),
        (N'Reyes, Ana', N'BSIS');
END
GO
