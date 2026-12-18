using System;
using System.Data;
using System.Text.RegularExpressions;
using Microsoft.Data.SqlClient;

namespace CapstoneApp
{
    public static class UserRepository
    {
        const int MaxUsername = 50;
        const int MinPassword = 8;
        const int MaxPassword = 128;

        // Returns null on success, otherwise a friendly error message.
        public static string CreateUser(string username, string password)
        {
            username = (username ?? "").Trim();
            if (username.Length < 3 || username.Length > MaxUsername || !Regex.IsMatch(username, "^[A-Za-z0-9._-]+$"))
                return "Username must be 3-50 characters: letters, numbers, dot, dash or underscore.";
            if (string.IsNullOrEmpty(password) || password.Length < MinPassword || password.Length > MaxPassword)
                return "Password must be 8 to 128 characters.";

            byte[] salt = PasswordHasher.NewSalt();          // a NEW random salt for EVERY user
            byte[] hash = PasswordHasher.Hash(password, salt);

            try
            {
                using (var conn = new SqlConnection(Database.GetConnectionString()))
                using (var cmd = new SqlCommand(
                    "INSERT INTO dbo.Users (Username, Salt, Hash) VALUES (@u, @s, @h)", conn))
                {
                    cmd.Parameters.Add("@u", SqlDbType.NVarChar, MaxUsername).Value = username;
                    cmd.Parameters.Add("@s", SqlDbType.VarBinary, PasswordHasher.SaltSize).Value = salt;
                    cmd.Parameters.Add("@h", SqlDbType.VarBinary, PasswordHasher.HashSize).Value = hash;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                Logger.Log("INFO", "Account created for user '" + username + "'");
                return null;
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601) return "That username is already taken.";
                Logger.Log("ERROR", "Create user failed: " + ex.Message);
                return "The account could not be created. Please try again.";
            }
        }

        // true only if the username exists AND the password matches. Throws SqlException if the DB is down.
        public static bool ValidateLogin(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || username.Length > MaxUsername ||
                string.IsNullOrEmpty(password) || password.Length > MaxPassword)
                return false;

            byte[] salt = null;
            byte[] hash = null;

            using (var conn = new SqlConnection(Database.GetConnectionString()))
            using (var cmd = new SqlCommand("SELECT Salt, Hash FROM dbo.Users WHERE Username = @u", conn))
            {
                cmd.Parameters.Add("@u", SqlDbType.NVarChar, MaxUsername).Value = username.Trim();
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        salt = (byte[])r["Salt"];
                        hash = (byte[])r["Hash"];
                    }
                }
            }

            if (salt == null)
            {
                // Unknown user: do the same amount of work anyway, so the response time
                // does not reveal whether the username exists.
                PasswordHasher.Hash(password, PasswordHasher.NewSalt());
                return false;
            }
            return PasswordHasher.Verify(password, salt, hash);
        }
    }
}
