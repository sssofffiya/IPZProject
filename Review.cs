namespace Server.Models
{
    public class Review
    {
        public int Id { get; set; }
        public string PassengerName { get; set; }
        public string Text { get; set; }
        public int Rating { get; set; }
        public string RouteName { get; set; }
    }
}
