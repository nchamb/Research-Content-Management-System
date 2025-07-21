using RCMS.Models.Entities;

namespace RMCS.Models.Entities
{
    public class Comment
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CommentedAt { get; set; }

        public int UserId { get; set; }
        public User User { get; set; }

        public int ResearchId { get; set; }
        public Research Research { get; set; }
    }
}
