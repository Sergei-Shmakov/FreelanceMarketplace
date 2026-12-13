using FreelancePlatform.Domain.Entities;
using FreelancePlatform.ValueObjects.Objects;
using FreelancePlatform.ValueObjects.Validators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FreelancePlatform.Infrastructure.EntityFramework.Configurations;

public sealed class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.ToTable("Skills");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).ValueGeneratedNever();

        builder.Property(x => x.Name)
            .HasConversion(value => value.Value, value => new Title(value))
            .HasMaxLength(TitleValidator.MAX_LENGTH)
            .IsRequired();
    }
}
