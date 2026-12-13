using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("Orders");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Title)
            .HasConversion(value => value.Value, value => new Title(value))
            .HasMaxLength(TitleValidator.MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.Description)
            .HasConversion(value => value.Value, value => new Description(value))
            .HasMaxLength(DescriptionValidator.MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.Budget)
            .HasConversion(value => value.Value, value => new Money(value))
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(x => x.Category)
            .HasConversion(value => value.Value, value => new CategoryName(value))
            .HasMaxLength(CategoryNameValidator.MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(x => x.Client)
            .WithMany()
            .HasForeignKey("ClientId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(x => x.Proposals);

        builder.HasMany<Proposal>("_proposals")
            .WithOne(x => x.Order)
            .HasForeignKey("OrderId")
            .OnDelete(DeleteBehavior.Cascade);
    }
}
