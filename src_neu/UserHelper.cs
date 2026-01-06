using Npgsql;
using MRP.Config;

namespace MRP.Helpers
{
    public static class UserHelper
    {
        public static int GetUserIdByUsername(string username)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = "SELECT id FROM users WHERE username = @username;";
            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@username", username);

            var result = cmd.ExecuteScalar();
            if (result == null)
                throw new Exception("User not found");

            return (int)result;
        }
    }
}
