namespace RCMS.Models.Entities
{
    public class FileMetadata
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string MimeType { get; set; } = string.Empty;

        public string FilePath { get; set; } = string.Empty;
        public long FileSize { get; set; }
        public string ExtractedKeywords { get; set; } = string.Empty;

        public int ResearchId { get; set; }
        public Research Research { get; set; } = null!;
    }
}
