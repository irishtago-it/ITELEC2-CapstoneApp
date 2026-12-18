using System.Data;
using Microsoft.Data.SqlClient;

namespace CapstoneApp
{
    // Sample table for the report. Replace with your own capstone tables.
    public static class StudentRepository
    {
        public static DataTable GetAll()
        {
            var table = new DataTable("Students");
            using (var conn = new SqlConnection(Database.GetConnectionString()))
            using (var cmd = new SqlCommand(
                "SELECT StudentId, FullName, Course, CreatedAt FROM dbo.Students ORDER BY StudentId", conn))
            using (var adapter = new SqlDataAdapter(cmd))
            {
                adapter.Fill(table);
            }
            return table;
        }

        public static void Add(string fullName, string course)
        {
            using (var conn = new SqlConnection(Database.GetConnectionString()))
            using (var cmd = new SqlCommand(
                "INSERT INTO dbo.Students (FullName, Course) VALUES (@n, @c)", conn))
            {
                cmd.Parameters.Add("@n", SqlDbType.NVarChar, 100).Value = fullName;
                cmd.Parameters.Add("@c", SqlDbType.NVarChar, 20).Value = course;
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
