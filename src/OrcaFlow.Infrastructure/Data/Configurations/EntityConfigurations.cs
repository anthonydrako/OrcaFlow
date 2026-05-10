using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using OrcaFlow.Domain.Entities;

namespace OrcaFlow.Infrastructure.Data.Configurations;

public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable("clients");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.CompanyName).HasMaxLength(200);
        builder.Property(x => x.Notes).HasMaxLength(2000);

        builder.OwnsOne(x => x.Email, e => {
            e.Property(p => p.Value).HasColumnName("email").HasMaxLength(200).IsRequired();
            e.HasIndex(p => p.Value).IsUnique();
        });
        builder.OwnsOne(x => x.Phone, p => {
            p.Property(v => v.Value).HasColumnName("phone").HasMaxLength(30);
        });
        builder.OwnsOne(x => x.Document, d => {
            d.Property(v => v.Value).HasColumnName("document").HasMaxLength(50);
        });
        builder.OwnsOne(x => x.Address, a => {
            a.Property(p => p.Street).HasColumnName("address_street").HasMaxLength(200);
            a.Property(p => p.City).HasColumnName("address_city").HasMaxLength(100);
            a.Property(p => p.State).HasColumnName("address_state").HasMaxLength(50);
            a.Property(p => p.ZipCode).HasColumnName("address_zip").HasMaxLength(20);
            a.Property(p => p.Country).HasColumnName("address_country").HasMaxLength(10);
            a.Property(p => p.Number).HasColumnName("address_number").HasMaxLength(20);
            a.Property(p => p.Complement).HasColumnName("address_complement").HasMaxLength(100);
        });

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("products");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(200).IsRequired();
        builder.Property(x => x.SKU).HasMaxLength(50);
        builder.Property(x => x.Unit).HasMaxLength(20).IsRequired();
        builder.Property(x => x.Category).HasMaxLength(100);
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.Description).HasMaxLength(2000);
        builder.HasIndex(x => x.SKU).IsUnique().HasFilter("\"SKU\" IS NOT NULL");
        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class QuoteConfiguration : IEntityTypeConfiguration<Quote>
{
    public void Configure(EntityTypeBuilder<Quote> builder)
    {
        builder.ToTable("quotes");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Number).HasMaxLength(20).IsRequired();
        builder.HasIndex(x => x.Number).IsUnique();
        builder.Property(x => x.DiscountPercent).HasPrecision(5, 2);
        builder.Property(x => x.DiscountAmount).HasPrecision(18, 2);
        builder.Property(x => x.Notes).HasMaxLength(4000);
        builder.Property(x => x.InternalNotes).HasMaxLength(4000);
        builder.Property(x => x.TermsAndConditions).HasMaxLength(8000);
        builder.Property(x => x.ViewToken).HasMaxLength(50);
        builder.Property(x => x.CloseReason).HasMaxLength(1000);

        builder.HasOne(q => q.Client)
            .WithMany(c => c.Quotes)
            .HasForeignKey(q => q.ClientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(q => q.Items)
            .WithOne()
            .HasForeignKey(i => i.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(q => q.Activities)
            .WithOne(a => a.Quote)
            .HasForeignKey(a => a.QuoteId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Ignore(x => x.Subtotal);
        builder.Ignore(x => x.TotalDiscount);
        builder.Ignore(x => x.Total);

        builder.HasQueryFilter(x => !x.IsDeleted);
    }
}

public class QuoteItemConfiguration : IEntityTypeConfiguration<QuoteItem>
{
    public void Configure(EntityTypeBuilder<QuoteItem> builder)
    {
        builder.ToTable("quote_items");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.ProductName).HasMaxLength(200).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.Unit).HasMaxLength(20);
        builder.Property(x => x.UnitPrice).HasPrecision(18, 2);
        builder.Property(x => x.Quantity).HasPrecision(10, 3);
        builder.Property(x => x.DiscountPercent).HasPrecision(5, 2);
        builder.Ignore(x => x.TotalPrice);
        builder.Ignore(x => x.CreatedBy);
    }
}

public class QuoteActivityConfiguration : IEntityTypeConfiguration<QuoteActivity>
{
    public void Configure(EntityTypeBuilder<QuoteActivity> builder)
    {
        builder.ToTable("quote_activities");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Description).HasMaxLength(1000).IsRequired();
    }
}
