using Microsoft.EntityFrameworkCore;
using MyPortfolio.Domain.Entities;

namespace Portfolio.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Projects> Projects { get; set; }
    public DbSet<Skills> Skills { get; set; }
    public DbSet<Contact> Messages { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
    }
}