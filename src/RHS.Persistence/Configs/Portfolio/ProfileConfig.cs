using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RHS.Domain.Portfolio;

namespace RHS.Persistence.Configs.Resume;

public class ProfileConfig : IEntityTypeConfiguration<ProfileEntity>
{
    public void Configure(EntityTypeBuilder<ProfileEntity> builder)
    {
        builder.HasKey(r => r.Id);
        builder.Property(r => r.Id).HasConversion(
            resume => resume.Value, 
            value => ResumeId.GetExisting(value).Value!);
        
        // Properties
        builder.OwnsOne(r => r.FullName, propertyBuilder =>
        {
            propertyBuilder.Property(p => p.FirstName);
            propertyBuilder.Property(p => p.LastName);
        });
        
        builder.OwnsOne(r => r.Address, propertyBuilder =>
        {
            propertyBuilder.Property(p => p.Street);
            propertyBuilder.Property(p => p.ZipCode);
            propertyBuilder.Property(p => p.City);
        });

        builder.Property(r => r.Email).HasConversion(
            email => email.Value,
            value => Email.Create(value, true).Value!);
        
        // One-to-many relationships
        builder.HasMany(r => r.Projects) // ProjectEntity
            .WithOne(p => p.ResumeEntity)
            .HasForeignKey(fk => fk.ResumeId);
    }
}