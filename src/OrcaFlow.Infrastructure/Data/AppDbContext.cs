using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using OrcaFlow.Domain.Entities;
using OrcaFlow.Infrastructure.Data.Configurations;
using OrcaFlow.Infrastructure.Identity;

namespace OrcaFlow.Infrastructure.Data;

public class AppDbContext : IdentityDbContext<AppUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Product> Products => Set<Product>();
    public DbSet<Quote> Quotes => Set<Quote>();
    public DbSet<QuoteItem> QuoteItems => Set<QuoteItem>();
    public DbSet<QuoteActivity> QuoteActivities => Set<QuoteActivity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new ClientConfiguration());
        builder.ApplyConfiguration(new ProductConfiguration());
        builder.ApplyConfiguration(new QuoteConfiguration());
        builder.ApplyConfiguration(new QuoteItemConfiguration());
        builder.ApplyConfiguration(new QuoteActivityConfiguration());

        // Rename ASP.NET Identity tables with prefix
        builder.Entity<AppUser>().ToTable("auth_users");
        foreach (var entity in builder.Model.GetEntityTypes())
        {
            var name = entity.GetTableName();
            if (name != null && name.StartsWith("AspNet"))
                entity.SetTableName(name.Replace("AspNet", "auth_"));
        }
    }
}
