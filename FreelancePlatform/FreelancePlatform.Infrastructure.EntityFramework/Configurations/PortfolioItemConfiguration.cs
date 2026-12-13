using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class PortfolioItemConfiguration : IEntityTypeConfiguration<PortfolioItem>
{
    public void Configure(EntityTypeBuilder<PortfolioItem> builder)
    {
        builder.ToTable("PortfolioItems");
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

        builder.Property(x => x.ImageUrl)
            .HasConversion(value => value.Value, value => new ImageUrl(value))
            .HasMaxLength(ImageUrlValidator.MAX_LENGTH)
            .IsRequired();
    }
}
