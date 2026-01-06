using Npgsql;
using MRP.Config;
using MRP.Models;


namespace MRP.Repositories
{
    public class UserRepository
    {
        public void CreateUser(User user)
        {
            using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            connection.Open();

            const string sql = @"
                INSERT INTO users (username, password)
                VALUES (@username, @password);
            ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@username", user.Username);
            cmd.Parameters.AddWithValue("@password", user.Password);

            cmd.ExecuteNonQuery();
        }

        public User? GetByUsername(string username)
        {
            using var connection = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            connection.Open();

            const string sql = @"
                SELECT id, username, password
                FROM users
                WHERE username = @username;
            ";

            using var cmd = new NpgsqlCommand(sql, connection);
            cmd.Parameters.AddWithValue("@username", username);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
                return null;

            return new User
            {
                Id = reader.GetInt32(0),
                Username = reader.GetString(1),
                Password = reader.GetString(2)
            };
        }
    }
}
