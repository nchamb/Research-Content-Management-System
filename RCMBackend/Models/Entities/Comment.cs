namespace RCMS.Models.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CommentedAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; } = null!;

        public int ResearchId { get; set; }
        public Research Research { get; set; } = null!;
    }
}
