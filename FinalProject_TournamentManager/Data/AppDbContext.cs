using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Tournament> Tournaments => Set<Tournament>();
    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Match> Matches => Set<Match>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(e =>
        {
            e.Property(u => u.Username).HasMaxLength(20).IsRequired();
            e.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<Tournament>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(50).IsRequired();
            e.Property(t => t.Sport).HasMaxLength(30).IsRequired();
            e.HasIndex(t => new { t.OwnerId, t.Name }).IsUnique();
            e.HasOne(t => t.Owner).WithMany(u => u.Tournaments)
             .HasForeignKey(t => t.OwnerId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Team>(e =>
        {
            e.Property(t => t.Name).HasMaxLength(40).IsRequired();
            e.HasIndex(t => new { t.TournamentId, t.Name }).IsUnique();
            e.HasOne(t => t.Tournament).WithMany(x => x.Teams)
             .HasForeignKey(t => t.TournamentId).OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Match>(e =>
        {
            e.HasOne(m => m.Tournament).WithMany(t => t.Matches)
             .HasForeignKey(m => m.TournamentId).OnDelete(DeleteBehavior.Cascade);

            // Two foreign keys to the same table: Restrict avoids "multiple cascade paths" in SQL Server
            e.HasOne(m => m.HomeTeam).WithMany()
             .HasForeignKey(m => m.HomeTeamId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(m => m.AwayTeam).WithMany()
             .HasForeignKey(m => m.AwayTeamId).OnDelete(DeleteBehavior.Restrict);

            e.ToTable(t => t.HasCheckConstraint("CK_Matches_Valid",
                "[HomeScore] >= 0 AND [AwayScore] >= 0 AND [HomeTeamId] <> [AwayTeamId]"));
        });
    }
}