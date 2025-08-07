namespace RCMS.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class ResearchDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string PdfFilePath { get; set; } = string.Empty;
        public DateTime UploadedAt { get; set; }

        public int UploadedById { get; set; }
        public string UploadedByName { get; set; } = string.Empty;
    }

    public class CreateResearchDto
    {
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public int UploadedById { get; set; }
    }

    public class UpdateResearchDto
    {
        public string Title { get; set; } = string.Empty;
        public string Abstract { get; set; } = string.Empty;
        public string Authors { get; set; } = string.Empty;
        public string PdfFilePath { get; set; } = string.Empty;
    }

    public class CommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; } = string.Empty;
        public DateTime CommentedAt { get; set; }
        public int UserId { get; set; }
        public int ResearchId { get; set; }
    }

    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class FileMetadataDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int ResearchId { get; set; }
    }
}
