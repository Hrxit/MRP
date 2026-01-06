using System.Collections.Generic;
using Npgsql;
using MRP.Config;

namespace MRP.Repositories
{
    public class RecommendationRepository
    {
        public IEnumerable<object> RecommendByGenre(int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                SELECT DISTINCT m.id, m.title, m.media_type
                FROM ratings r
                JOIN media_genres g ON g.media_id = r.media_id
                JOIN media m ON m.id = g.media_id
                WHERE r.user_id = @user AND r.stars >= 4;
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
                    mediaType = reader.GetString(2)
                });
            }

            return list;
        }

        public IEnumerable<object> RecommendByContent(int userId)
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                SELECT DISTINCT m.id, m.title, m.media_type
                FROM ratings r
                JOIN media m ON m.id = r.media_id
                WHERE r.user_id = @user AND r.stars >= 4;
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
                    mediaType = reader.GetString(2)
                });
            }

            return list;
        }
    }
}
