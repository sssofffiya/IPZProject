using System.Data.SQLite;

namespace Server
{
    public static class Database
    {
        public static SQLiteConnection GetConnection()
        {
            var conn = new SQLiteConnection("Data Source=bus.db");
            conn.Open();
            return conn;
        }
    }
}

