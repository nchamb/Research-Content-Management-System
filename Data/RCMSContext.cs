namespace RMCS.Data
{
    using Microsoft.EntityFrameworkCore;
    using RCMS.Models.Entities;
    using RMCS.Models.Entities;

    public class RCMSContext : DbContext
    {
        public RCMSContext(DbContextOptions<RCMSContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Research> Researches { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ResearchTag> ResearchTags { get; set; }
        public DbSet<FileMetadata> FileMetadatas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ResearchTag>()
                .HasKey(rt => new { rt.ResearchId, rt.TagId });

            modelBuilder.Entity<ResearchTag>()
                .HasOne(rt => rt.Research);
                //.WithMany(r => r.ResearchTags)
                //.HasForeignKey(rt => rt.ResearchId);

            modelBuilder.Entity<ResearchTag>()
                .HasOne(rt => rt.Tag)
                .WithMany(t => t.ResearchTags)
                .HasForeignKey(rt => rt.TagId);
        }
    }
}
