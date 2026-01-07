using Server.Models;
using Server.Services;
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Server
{
    public class TcpServer
    {
        public void Start()
        {
            TcpListener listener = new TcpListener(IPAddress.Any, 5000);
            listener.Start();

            Console.WriteLine("TCP сервер запущено...");

            while (true)
            {
                var client = listener.AcceptTcpClient();
                var stream = client.GetStream();

                byte[] buffer = new byte[2048];
                int bytes = stream.Read(buffer, 0, buffer.Length);
                string request = Encoding.UTF8.GetString(buffer, 0, bytes);

                string response = HandleCommand(request);

                byte[] data = Encoding.UTF8.GetBytes(response);
                stream.Write(data, 0, data.Length);

                client.Close();
            }
        }

        private string HandleCommand(string request)
        {
            try
            {
                var parts = request.Split('|');
                string command = parts[0];

                switch (command)
                {
                    case "CREATE_TICKET":
                        new TicketService().CreateTicket(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]),
                            double.Parse(parts[4])
                        );
                        return "Квиток створено";

                    case "EDIT_TICKET":
                        new TicketService().EditTicket(
                            int.Parse(parts[1]),
                            parts[2],
                            parts[3],
                            int.Parse(parts[4]),
                            double.Parse(parts[5])
                        );
                        return "Квиток оновлено";

                    case "GET_TICKETS":
                        var tickets = new TicketService().GetTickets();
                        return string.Join("\n", tickets);

                    case "CREATE_BOOKING":
                        new BookingService().CreateBooking(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3])
                        );
                        return "Бронювання успішне";

                    case "GET_BOOKINGS":
                        var bookings = new BookingService().GetBookings();
                        return string.Join("\n", bookings);

                    case "CREATE_REVIEW":
                        new ReviewService().CreateReview(
                            parts[1],
                            parts[2],
                            int.Parse(parts[3]),
                            parts[4]
                        );
                        return "Відгук додано";

                    case "ADD_USER":
                        new UserBonusService().AddUser(parts[1]);
                        return "Користувача додано";

                    default:
                        return "Невідома команда";
                }
            }
            catch (Exception ex)
            {
                return "ПОМИЛКА: " + ex.Message;
            }
        }
    }
}
