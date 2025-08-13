using RCMS.Models.Entities;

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

    public class TagCreateDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class TagUpdateDto
    {
        public string Name { get; set; } = string.Empty;
    }

    public class TagReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<int> ResearchIds { get; set; } = new();
    }

    public class ResearchTagDto
    {
        public int ResearchId { get; set; }
        public int TagId { get; set; }
    }

    public class ResearchTagBulkDto
    {
        public int ResearchId { get; set; }
        public List<int> TagIds { get; set; } = new();
    }

    public class ResearchTagReadDto
    {
        public int ResearchId { get; set; }
        public string ResearchTitle { get; set; } = string.Empty;
        public List<int> TagIds { get; set; } = new();
    }

    public class FileMetadataDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public int ResearchId { get; set; }
    }

    public class LoginDto
    {
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
    public class RegisterDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Role { get; set; } = "User"; // Default role
    }
    public class AuthResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    public class RatingDto
    {
        public int Id { get; set; }
        public int Value { get; set; }
        public DateTime RatedAt { get; set; }
        public int ResearchId { get; set; }
        public string ResearchTitle { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty;
    }

    public class RatingCreateDto
    {
        public int Value { get; set; }
        public int ResearchId { get; set; }
        public int UserId { get; set; }
    }
}
