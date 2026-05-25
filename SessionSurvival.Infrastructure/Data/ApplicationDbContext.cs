using Microsoft.EntityFrameworkCore;
using SessionSurvival.Application.Common.Interfaces;
using SessionSurvival.Domain.Entities;

namespace SessionSurvival.Infrastructure.Data;

public class ApplicationDbContext : DbContext, IApplicationDbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<Student> Students { get; set; }
    public DbSet<Card> Cards { get; set; }
    public DbSet<Enemy> Enemies { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Card>(builder =>
        {
            builder.HasKey(c => c.Id);

            builder.OwnsMany(c => c.Effects, navigationBuilder =>
            {
                navigationBuilder.ToJson();
            });
        });

        modelBuilder.Entity<Student>(builder =>
        {
            builder.HasKey(s => s.Id);
        });

        modelBuilder.Entity<Enemy>(builder =>
        {
            builder.HasKey(e => e.Id);
        });
    }
}