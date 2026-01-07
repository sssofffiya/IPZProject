namespace Server.Models
{
    public class Ticket
    {
        public int Id { get; set; }
        public string RouteName { get; set; }
        public string DepartureTime { get; set; }
        public int SeatNumber { get; set; }
        public double Price { get; set; }
        public bool IsSold { get; set; }
    }
}
