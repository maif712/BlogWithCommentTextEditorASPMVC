using BlogWithCommentTextEditorASPMVC.Models.Entities.Blog;
using BlogWithCommentTextEditorASPMVC.Models.Entities.Comment;
using BlogWithCommentTextEditorASPMVC.Models.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace BlogWithCommentTextEditorASPMVC.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
    {
        public DbSet<AppUser> AppUsers { get; set; }
        public DbSet<BlogPost> BlogPosts { get; set; }
        public DbSet<CommentEntity> Comments { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // AppUser → BlogPosts
            modelBuilder.Entity<BlogPost>()
                .HasOne(bp => bp.AppUser)
                .WithMany(u => u.BlogPosts)
                .HasForeignKey(bp => bp.AppUserId)
                .OnDelete(DeleteBehavior.Restrict); // prevent cascade

            // AppUser → Comments
            modelBuilder.Entity<CommentEntity>()
                .HasOne(c => c.AppUser)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.AppUserId)
                .OnDelete(DeleteBehavior.Restrict); // prevent cascade

            // BlogPost → Comments
            modelBuilder.Entity<CommentEntity>()
                .HasOne(c => c.BlogPost)
                .WithMany(bp => bp.Comments)
                .HasForeignKey(c => c.BlogPostId)
                .OnDelete(DeleteBehavior.Cascade); // safe to cascade here
        }

    }
}
