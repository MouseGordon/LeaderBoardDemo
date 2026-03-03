using Microsoft.EntityFrameworkCore;
using LeaderBoardProject.Models;

namespace LeaderBoardProject.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<LeaderboardEntry> LeaderboardEntries => Set<LeaderboardEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<LeaderboardEntry>()
            .HasIndex(x => x.PlayerId);
    }
}
