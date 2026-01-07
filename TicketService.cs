
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Server.Services
{
    public class TicketService
    {
        public bool CreateTicket(string route, string time, int seat, double price)
        {
            try
            {
                using var conn = Database.GetConnection();

                var check = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Tickets WHERE RouteName=@r AND DepartureTime=@t AND SeatNumber=@s",
                    conn);

                check.Parameters.AddWithValue("@r", route);
                check.Parameters.AddWithValue("@t", time);
                check.Parameters.AddWithValue("@s", seat);

                if ((long)check.ExecuteScalar() > 0)
                    throw new Exception("Квиток вже існує");

                var cmd = new SQLiteCommand(
                    "INSERT INTO Tickets(RouteName,DepartureTime,SeatNumber,Price,IsSold) VALUES(@r,@t,@s,@p,0)",
                    conn);

                cmd.Parameters.AddWithValue("@r", route);
                cmd.Parameters.AddWithValue("@t", time);
                cmd.Parameters.AddWithValue("@s", seat);
                cmd.Parameters.AddWithValue("@p", price);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool EditTicket(int ticketId, string route, string time, int seat, double price)
        {
            try
            {
                using var conn = Database.GetConnection();

                var check = new SQLiteCommand(
                    "SELECT COUNT(*) FROM Tickets WHERE Id=@id",
                    conn);

                check.Parameters.AddWithValue("@id", ticketId);

                if ((long)check.ExecuteScalar() == 0)
                    throw new Exception("Квиток не знайдено");

                var cmd = new SQLiteCommand(
                    "UPDATE Tickets SET RouteName=@r, DepartureTime=@t, SeatNumber=@s, Price=@p WHERE Id=@id",
                    conn);

                cmd.Parameters.AddWithValue("@r", route);
                cmd.Parameters.AddWithValue("@t", time);
                cmd.Parameters.AddWithValue("@s", seat);
                cmd.Parameters.AddWithValue("@p", price);
                cmd.Parameters.AddWithValue("@id", ticketId);

                cmd.ExecuteNonQuery();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<string> GetTickets()
        {
            var result = new List<string>();
            using var conn = Database.GetConnection();

            var cmd = new SQLiteCommand(
                "SELECT Id, RouteName, DepartureTime, SeatNumber, Price FROM Tickets",
                conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                result.Add(
                    $"#{reader["Id"]}: {reader["RouteName"]}, {reader["DepartureTime"]}, місце {reader["SeatNumber"]}, {reader["Price"]} грн");
            }

            return result;
        }
    }
}
