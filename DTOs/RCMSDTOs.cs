namespace RCMS.DTOs
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
    }

    public class ResearchDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Abstract { get; set; }

        public string UploadedAt { get; set; }
        public int UserId { get; set; }
    }

    public class CommentDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CommentedAt { get; set; }
        public int UserId { get; set; }
        public int ResearchId { get; set; }
    }

    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

    public class FileMetadataDto
    {
        public int Id { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public int ResearchId { get; set; }
    }
}
