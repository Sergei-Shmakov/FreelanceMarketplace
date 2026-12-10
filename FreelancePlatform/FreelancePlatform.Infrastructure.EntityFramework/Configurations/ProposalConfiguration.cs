using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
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
            .HasMaxLength(4000)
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

        // Один исполнитель может отправить только один отклик на конкретный заказ.
        builder.HasIndex("OrderId", "FreelancerId")
            .IsUnique()
            .HasDatabaseName("IX_Proposals_OrderId_FreelancerId");
    }
}
