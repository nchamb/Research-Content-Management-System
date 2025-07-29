namespace RCMS.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;

        public ICollection<Research> ResearchSubmissions { get; set; } = new List<Research>();
        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
    }

}