using Microsoft.EntityFrameworkCore;
using RCMS.Models.Entities;

namespace RCMS.Data
{
    public class RCMSContext(DbContextOptions<RCMSContext> options) : DbContext(options)
    {
        public DbSet<User> Users { get; set; }
        public DbSet<Research> Researches { get; set; }
        public DbSet<Comment> Comments { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<ResearchTag> ResearchTags { get; set; }
        public DbSet<FileMetadata> FileMetadatas { get; set; }

        public DbSet<Rating> Ratings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ResearchTag>()
                .HasKey(rt => new { rt.ResearchId, rt.TagId });

            modelBuilder.Entity<ResearchTag>()
                .HasOne(rt => rt.Research)
                .WithMany(r => r.ResearchTags)
                .HasForeignKey(rt => rt.ResearchId);

            modelBuilder.Entity<ResearchTag>()
                .HasOne(rt => rt.Tag)
                .WithMany(t => t.ResearchTags)
                .HasForeignKey(rt => rt.TagId);

            modelBuilder.Entity<Research>().ToTable("Research");
            modelBuilder.Entity<User>().ToTable("Users");
            modelBuilder.Entity<Comment>().ToTable("Comments");
            modelBuilder.Entity<Tag>().ToTable("Tags");
            modelBuilder.Entity<ResearchTag>().ToTable("ResearchTags");
        }

    }
}
