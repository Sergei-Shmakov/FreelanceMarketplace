using FreelancePlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FreelancePlatform.Infrastructure.EntityFramework;

public class ApplicationDbContext(
    DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<Proposal> Proposals => Set<Proposal>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<Review> Reviews => Set<Review>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<PortfolioItem> PortfolioItems => Set<PortfolioItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("FreelancePlatform_Id_seq");

        modelBuilder.ApplyConfigurationsFromAssembly(
            typeof(ApplicationDbContext).Assembly);

        base.OnModelCreating(modelBuilder);
    }
}
