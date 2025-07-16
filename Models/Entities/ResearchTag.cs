namespace RMCS.Models.Entities
{
    public class ResearchTag
    {
        public int ResearchId { get; set; }
        public Research Research { get; set; }

        public int TagId { get; set; }
        public Tag Tag { get; set; }
    }
}
