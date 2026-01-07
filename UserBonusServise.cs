using System.Data.SQLite;

namespace Server.Services
{
    public class UserBonusService
    {
        public void AddUser(string name)
        {
            using var conn = Database.GetConnection();

            var cmd = new SQLiteCommand(
                "INSERT INTO Users(Name, BonusPoints) VALUES(@n, 0)",
                conn);

            cmd.Parameters.AddWithValue("@n", name);
            cmd.ExecuteNonQuery();
        }
    }
}
