using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class ReviewConfiguration : IEntityTypeConfiguration<Review>
{
    public void Configure(EntityTypeBuilder<Review> builder)
    {
        builder.ToTable("Reviews", table =>
        {
            table.HasCheckConstraint(
                "CK_Reviews_Rating_Range",
                "\"Rating\" BETWEEN 1 AND 5");
        });

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Rating)
            .HasConversion(value => value.Value, value => new Rating(value))
            .IsRequired();

        // Внешние ключи задаются как теневые свойства, так как CLR-свойств ContractId и ReviewerId нет.
        builder.Property<Guid>("ContractId");
        builder.Property<Guid>("ReviewerId");

        // Один участник контракта может оставить только один отзыв по этому контракту.
        builder.HasIndex("ContractId", "ReviewerId")
            .IsUnique()
            .HasDatabaseName("IX_Reviews_ContractId_ReviewerId");

        builder.Property(x => x.Comment)
            .HasConversion(value => value.Value, value => new ReviewComment(value))
            .HasMaxLength(ReviewCommentValidator.MAX_LENGTH)
            .IsRequired();

        builder.HasOne(x => x.Contract)
            .WithMany()
            .HasForeignKey("ContractId")
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Reviewer)
            .WithMany()
            .HasForeignKey("ReviewerId")
            .OnDelete(DeleteBehavior.Restrict);
    }
}
