using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class ProposalConfiguration : IEntityTypeConfiguration<Proposal>
{
    public void Configure(EntityTypeBuilder<Proposal> builder)
    {
        builder.ToTable("Proposals");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Message)
            .HasConversion(value => value.Value, value => new Description(value))
            .HasMaxLength(DescriptionValidator.MAX_LENGTH)
            .IsRequired();

        builder.Property(x => x.ProposedPrice)
            .HasConversion(value => value.Value, value => new Money(value))
            .HasColumnType("numeric(18,2)")
            .IsRequired();

        builder.Property(x => x.Status)
            .HasConversion<int>()
            .IsRequired();

        builder.HasOne(x => x.Freelancer)
            .WithMany()
            .HasForeignKey("FreelancerId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex("OrderId", "FreelancerId")
            .IsUnique()
            .HasDatabaseName("IX_Proposals_OrderId_FreelancerId");
    }
}
