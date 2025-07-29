using RCMS.Models.Entities;

namespace RCMS.Models.Entities
{
    public class Research
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string PdfFilePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }

        public int UploadedById { get; set; }
        public User UploadedBy { get; set; } = null!;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<ResearchTag> ResearchTags { get; set; } = new List<ResearchTag>();
    }
}
