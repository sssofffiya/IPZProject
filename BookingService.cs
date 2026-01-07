using Server;
using System.Collections.Generic;
using System.Data.SQLite;

namespace Server.Services
{
    public class BookingService
    {
        public bool CreateBooking(string name, string phone, int ticketId)
        {
            using var conn = Database.GetConnection();

            var check = new SQLiteCommand(
                "SELECT IsSold FROM Tickets WHERE Id=@id", conn);
            check.Parameters.AddWithValue("@id", ticketId);

            var result = check.ExecuteScalar();
            if (result == null || (long)result == 1)
                throw new System.Exception("Квиток недоступний");

            var book = new SQLiteCommand(
                "INSERT INTO Bookings(PassengerName,PhoneNumber,TicketId) VALUES(@n,@p,@t)",
                conn);

            book.Parameters.AddWithValue("@n", name);
            book.Parameters.AddWithValue("@p", phone);
            book.Parameters.AddWithValue("@t", ticketId);
            book.ExecuteNonQuery();

            var update = new SQLiteCommand(
                "UPDATE Tickets SET IsSold=1 WHERE Id=@id", conn);
            update.Parameters.AddWithValue("@id", ticketId);
            update.ExecuteNonQuery();

            return true;
        }

        public List<string> GetBookings()
        {
            var list = new List<string>();
            using var conn = Database.GetConnection();

            var cmd = new SQLiteCommand(
                "SELECT PassengerName, PhoneNumber, TicketId FROM Bookings", conn);

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(
                    $"{reader["PassengerName"]} | {reader["PhoneNumber"]} | Ticket #{reader["TicketId"]}");
            }

            return list;
        }
    }
}
