using Npgsql;

public class RatingLikeRepository
{
    private readonly string _connectionString;

    public RatingLikeRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public bool Exists(int ratingId, int userId)
    {
        using var con = new NpgsqlConnection(_connectionString);
        con.Open();

        var cmd = new NpgsqlCommand(
            "SELECT 1 FROM rating_likes WHERE rating_id=@r AND user_id=@u", con);

        cmd.Parameters.AddWithValue("r", ratingId);
        cmd.Parameters.AddWithValue("u", userId);

        return cmd.ExecuteScalar() != null;
    }

    public void Add(int ratingId, int userId)
    {
        using var con = new NpgsqlConnection(_connectionString);
        con.Open();

        var cmd = new NpgsqlCommand(
            @"INSERT INTO rating_likes (rating_id, user_id)
              VALUES (@r, @u)", con);

        cmd.Parameters.AddWithValue("r", ratingId);
        cmd.Parameters.AddWithValue("u", userId);

        cmd.ExecuteNonQuery();
    }

    public int CountLikes(int ratingId)
    {
        using var con = new NpgsqlConnection(_connectionString);
        con.Open();

        var cmd = new NpgsqlCommand(
            "SELECT COUNT(*) FROM rating_likes WHERE rating_id=@r", con);

        cmd.Parameters.AddWithValue("r", ratingId);
        return Convert.ToInt32(cmd.ExecuteScalar());
    }
}
