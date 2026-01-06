using System.Collections.Generic;
using Npgsql;
using MRP.Config;

namespace MRP.Repositories
{
    public class FavoriteRepository
    {
        public void AddFavorite(int userId, int mediaId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                INSERT INTO favorites (user_id, media_id)
                VALUES (@user, @media)
                ON CONFLICT DO NOTHING;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@media", mediaId);

            cmd.ExecuteNonQuery();
        }

        public void RemoveFavorite(int userId, int mediaId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                DELETE FROM favorites
                WHERE user_id = @user AND media_id = @media;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);
            cmd.Parameters.AddWithValue("@media", mediaId);

            cmd.ExecuteNonQuery();
        }

        public IEnumerable<object> GetFavorites(int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                SELECT
                    m.id,
                    m.title,
                    m.media_type,
                    m.release_year
                FROM favorites f
                JOIN media m ON m.id = f.media_id
                WHERE f.user_id = @user;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@user", userId);

            using var reader = cmd.ExecuteReader();
            var list = new List<object>();

            while (reader.Read())
            {
                list.Add(new
                {
                    id = reader.GetInt32(0),
                    title = reader.GetString(1),
                    mediaType = reader.GetString(2),
                    releaseYear = reader.IsDBNull(3) ? (int?)null : reader.GetInt32(3)

                });
            }

            return list;
        }
    }
}
