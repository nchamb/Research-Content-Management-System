namespace RMCS.Models.Entities
{
    public class Tag
    {
        public int Id { get; set; }
        public string Name { get; set; }

        public ICollection<ResearchTag> ResearchTags { get; set; }
    }
}
