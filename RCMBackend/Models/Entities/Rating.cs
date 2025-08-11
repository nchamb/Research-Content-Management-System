namespace RCMS.Models.Entities
{
    public class Rating
    {
        public int Id { get; set; }

        // Rating value, 1–5 stars
        public int Value { get; set; }

        public DateTime RatedAt { get; set; } = DateTime.UtcNow;

       
        public int ResearchId { get; set; }
        public Research Research { get; set; } = null!;

        public int UserId { get; set; }
        public User User { get; set; } = null!;
    }
}
