using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PhoneSysteam.Domain.Entities;

namespace PhoneSysteam.Infrastructure.Persistence.Configurations;

public class PhoneConfiguration : IEntityTypeConfiguration<Phone>
{
    public void Configure(EntityTypeBuilder<Phone> builder)
    {
        builder.HasKey(p => p.PhoneId);

        builder.Property(p => p.Model)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Name)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(p => p.Color)
            .IsRequired()
            .HasMaxLength(30);

        builder.Property(p => p.CountryMadeIn)
            .IsRequired()
            .HasMaxLength(50);

    }
}