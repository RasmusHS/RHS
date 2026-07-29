using Microsoft.EntityFrameworkCore;
using RHS.Domain.Portfolio;

namespace RHS.Persistence;

public class PortfolioDbContext : DbContext
{
    public PortfolioDbContext(DbContextOptions options) : base(options)
    {
    }
    
    public DbSet<ProfileEntity> Profile { get; set; }
    public DbSet<ProjectEntity> Projects { get; set; }
    
    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return base.SaveChangesAsync(cancellationToken);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PortfolioDbContext).Assembly);   
    }
}