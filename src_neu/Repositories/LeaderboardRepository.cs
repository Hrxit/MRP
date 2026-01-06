using System.Collections.Generic;
using Npgsql;
using MRP.Config;

namespace MRP.Repositories
{
    public class LeaderboardRepository
    {
        public IEnumerable<object> GetLeaderboard()
        {
            using var conn = new NpgsqlConnection(DatabaseConfig.ConnectionString);
            conn.Open();

            const string sql = @"
                SELECT id, username, total_ratings
                FROM leaderboard;
            ";

            using var cmd = new NpgsqlCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            var list = new List<object>();

            while (reader.Read())
            {
                list.Add(new
                {
                    userId = reader.GetInt32(0),
                    username = reader.GetString(1),
                    totalRatings = reader.GetInt32(2)
                });
            }

            return list;
        }
    }
}
