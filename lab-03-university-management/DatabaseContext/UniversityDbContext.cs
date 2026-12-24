using DatabaseModels;
using Microsoft.EntityFrameworkCore;

namespace DatabaseContext;

public class UniversityDbContext : DbContext
{
    public UniversityDbContext(DbContextOptions<UniversityDbContext> options)
        : base(options){}

    public DbSet<StudentEntity> Students { get; set; }
    public DbSet<GroupEntity> Groups { get; set; }
    public DbSet<CuratorEntity> Curators { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<StudentEntity>()
            .HasOne(s => s.Group)
            .WithMany(g => g.Students)
            .HasForeignKey(s => s.GroupId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<CuratorEntity>()
            .HasOne(c => c.Group)
            .WithOne(g => g.Curator)
            .HasForeignKey<CuratorEntity>(c => c.GroupId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<GroupEntity>()
            .Property(g => g.CreationDate)
            .HasColumnType("date");
    }
}
