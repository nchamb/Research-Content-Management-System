using RCMS.Models.Entities;

namespace RMCS.Models.Entities
{
    public class Research
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Abstract { get; set; }
        public string Authors { get; set; }
        public string PdfFilePath { get; set; }
        public DateTime UploadedAt { get; set; }

        public int UploadedById { get; set; }
        public User UploadedBy { get; set; }

        //public ICollection<Comment> Comments { get; set; }
        //public ICollection<ResearchTag> ResearchTags { get; set; }
    }
}
