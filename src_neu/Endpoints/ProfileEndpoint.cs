using System.Net;
using Newtonsoft.Json;
using Npgsql;
using MRP.Config;
using MRP.Helpers;

namespace MRP.Endpoints
{
    public class ProfileEndpoint
    {
        public void Handle(HttpListenerRequest request, HttpListenerResponse response, int profileUserId)
        {
            try
            {
                if (request.HttpMethod != "GET" && request.HttpMethod != "PUT")
                {
                    HttpResponseHelper.Error(response, 405, "Method not allowed");
                    return;
                }

                if (request.HttpMethod == "GET")
                {
                    HandleGet(response, profileUserId);
                    return;
                }

                HandleUpdate(request, response, profileUserId);
            }
            catch
            {
                HttpResponseHelper.Error(response, 500, "Internal server error");
            }
        }

        private void HandleGet(HttpListenerResponse response, int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = """
                SELECT id, username, email, favorite_genre
                FROM users
                WHERE id = @id;
            """;

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);

            using var reader = cmd.ExecuteReader();
            if (!reader.Read())
            {
                HttpResponseHelper.Error(response, 404, "User not found");
                return;
            }

            HttpResponseHelper.Json(response, 200, new
            {
                id = reader.GetInt32(0),
                username = reader.GetString(1),
                email = reader.IsDBNull(2) ? null : reader.GetString(2),
                favoriteGenre = reader.IsDBNull(3) ? null : reader.GetString(3)
            });
        }

        private void HandleUpdate(HttpListenerRequest request, HttpListenerResponse response, int userId)
        {
            var body = new StreamReader(request.InputStream).ReadToEnd();
            var data = JsonConvert.DeserializeObject<UpdateProfileRequest>(body);

            if (data == null)
            {
                HttpResponseHelper.Error(response, 400, "Bad request");
                return;
            }

            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = """
                UPDATE users
                SET email = @email,
                    favorite_genre = @genre
                WHERE id = @id;
            """;

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.Parameters.AddWithValue("@email", (object?)data.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@genre", (object?)data.FavoriteGenre ?? DBNull.Value);

            cmd.ExecuteNonQuery();
            HttpResponseHelper.NoContent(response);
        }

        private class UpdateProfileRequest
        {
            public string? Email { get; set; }
            public string? FavoriteGenre { get; set; }
        }
    }
}
