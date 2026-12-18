using System;
using System.IO;
using System.Text.Json;
using Microsoft.Data.SqlClient;

namespace CapstoneApp
{
    public static class Database
    {
        static string connectionString;

        // Read from appsettings.json (next to the .exe). No server names or passwords in C# code.
        public static string GetConnectionString()
        {
            if (connectionString == null)
            {
                string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                using (JsonDocument doc = JsonDocument.Parse(File.ReadAllText(path)))
                {
                    connectionString = doc.RootElement
                        .GetProperty("ConnectionStrings")
                        .GetProperty("Default")
                        .GetString();
                }
            }
            return connectionString;
        }

        // Creates the database and tables if they do not exist yet (same as Database\CapstoneDb.sql).
        // This is what makes the "clean machine" test work without running a script by hand.
        public static void EnsureCreated()
        {
            var builder = new SqlConnectionStringBuilder(GetConnectionString());
            string dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var conn = new SqlConnection(builder.ConnectionString))
            using (var cmd = new SqlCommand(
                "IF DB_ID(@name) IS NULL BEGIN " +
                "DECLARE @sql nvarchar(400) = N'CREATE DATABASE ' + QUOTENAME(@name); EXEC(@sql); END", conn))
            {
                cmd.Parameters.AddWithValue("@name", dbName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            const string tables = @"
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserId    INT IDENTITY(1,1) PRIMARY KEY,
    Username  NVARCHAR(50)  NOT NULL UNIQUE,
    Salt      VARBINARY(16) NOT NULL,
    Hash      VARBINARY(32) NOT NULL,
    CreatedAt DATETIME2     NOT NULL DEFAULT SYSUTCDATETIME()
);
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
        (N'Maria ""Mia"" Santos', N'BSCS'),
        (N'Reyes, Ana', N'BSIS');
END";
            using (var conn = new SqlConnection(GetConnectionString()))
            using (var cmd = new SqlCommand(tables, conn))
            {
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
