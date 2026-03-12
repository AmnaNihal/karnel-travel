namespace KarnelTravel.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Email { get; set; }
        public required string Message { get; set; }
        public required int Rating { get; set; }
        public DateTime SubmittedAt { get; set; }
    }
}
