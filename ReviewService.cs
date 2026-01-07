using System.Data.SQLite;

namespace Server.Services
{
    public class ReviewService
    {
        public void CreateReview(string name, string text, int rating, string route)
        {
            using var conn = Database.GetConnection();

            var cmd = new SQLiteCommand(
                "INSERT INTO Reviews(PassengerName, Text, Rating, RouteName) VALUES(@n,@t,@r,@route)",
                conn);

            cmd.Parameters.AddWithValue("@n", name);
            cmd.Parameters.AddWithValue("@t", text);
            cmd.Parameters.AddWithValue("@r", rating);
            cmd.Parameters.AddWithValue("@route", route);

            cmd.ExecuteNonQuery();
        }
    }
}
