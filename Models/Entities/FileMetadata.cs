namespace RMCS.Models.Entities
{
    public class FileMetadata
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string MimeType { get; set; }

        public string FilePath { get; set; }
        public long FileSize { get; set; }
        public string ExtractedKeywords { get; set; }

        public int ResearchId { get; set; }
        public Research Research { get; set; }
    }
}
