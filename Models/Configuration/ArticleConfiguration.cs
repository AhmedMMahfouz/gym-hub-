using Gym_Hub.Models.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Gym_Hub.Models.Configuration
{
    public class ArticleConfiguration : IEntityTypeConfiguration<Article>
    {
        public void Configure(EntityTypeBuilder<Article> builder)
        {
            
            builder.Property(A => A.Title)
                .HasMaxLength(150);
            //Composite Unique 
            builder.HasIndex(A => new {A.CoachId,A.Title}).IsUnique();
            builder.Property(A => A.Content)
                .HasMaxLength(2500);
            builder.HasOne(A => A.Coach)
                .WithMany(c => c.Articles)
                .HasForeignKey(A => A.CoachId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.HasMany(A => A.FeedBacks)
                .WithOne(f => f.Article)
                .HasForeignKey(f => f.ArticleId)
                .OnDelete(DeleteBehavior.Cascade);
            builder.ToTable("Articles");

        }
    }
}
