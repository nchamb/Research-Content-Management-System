using RMCS.Models.Entities;

namespace RCMS.Models.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }

        //public ICollection<Research> ResearchSubmissions { get; set; }
        //public ICollection<Comment> Comments { get; set; }
    }

}