using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasConversion(value => value.Value, value => new UserName(value))
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.Email)
            .HasConversion(value => value.Value, value => new Email(value))
            .HasMaxLength(320)
            .IsRequired();

        builder.HasIndex(x => x.Email)
            .IsUnique()
            .HasDatabaseName("IX_Users_Email");

        builder.Property(x => x.PasswordHash)
            .HasConversion(value => value.Value, value => new PasswordHash(value))
            .HasMaxLength(512)
            .IsRequired();

        builder.Property(x => x.Role)
            .HasConversion<int>()
            .IsRequired();

        // Вычисляемое свойство не хранится в таблице.
        builder.Ignore(x => x.Rating);

        // Коллекции представлены приватными полями, как в доменной модели.
        builder.Ignore(x => x.Skills);
        builder.Ignore(x => x.Portfolio);
        builder.Ignore(x => x.Reviews);

        builder.HasMany<Skill>("_skills")
            .WithOne()
            .HasForeignKey("UserId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<PortfolioItem>("_portfolio")
            .WithOne()
            .HasForeignKey("UserId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany<Review>("_reviews")
            .WithOne(x => x.TargetUser)
            .HasForeignKey("TargetUserId")
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);
    }
}
