using Microsoft.EntityFrameworkCore;

namespace URLShortner.Core
{
    public class UrlDbContext : DbContext
    {
        public UrlDbContext(DbContextOptions<UrlDbContext> options) : base(options)
        {
        }

        public DbSet<UrlEntry> Urls { get; set; } = null!;
        public DbSet<QueueMessage> QueueMessages { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<UrlEntry>()
                .HasIndex(u => u.ShortCode)
                .IsUnique();

            modelBuilder.Entity<QueueMessage>()
                .HasIndex(m => m.IsProcessed);
        }
    }
}
