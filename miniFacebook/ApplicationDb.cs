using Microsoft.EntityFrameworkCore;
using miniFacebook.Models;

namespace miniFacebook
{
    public class ApplicationDb:DbContext
    {
        public ApplicationDb(DbContextOptions<ApplicationDb> options)
            :base(options) 
        {

        }
        public DbSet<Users>users { get; set; }
        public DbSet<Posts> posts { get; set; }
        public DbSet<Comments> comments { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            //user-posts
            modelBuilder.Entity<Posts>()
                .HasOne(p => p.User)
                .WithMany(u => u.Posts)
                .HasForeignKey(p => p.userId);
            //users-comment
            modelBuilder.Entity<Comments>()
                .HasOne(c => c.User)
                .WithMany(u => u.Comments)
                .HasForeignKey(c => c.userId)
                .OnDelete(DeleteBehavior.Restrict);
            // posts-comments
            modelBuilder.Entity<Comments>()
                .HasOne(c => c.Post)
                .WithMany(p => p.Comments)
                .HasForeignKey(c => c.postId);
        }
    }
}
