using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RHS.Domain.Portfolio;

namespace RHS.Persistence.Configs.Resume;

public class ProfileConfig : IEntityTypeConfiguration<ProfileEntity>
{
    public void Configure(EntityTypeBuilder<ProfileEntity> builder)
    {
        builder.HasKey(r => r.Id);

        // One-to-many relationships
        builder.HasMany(r => r.Projects) // ProjectEntity
            .WithOne(p => p.ProfileEntity)
            .HasForeignKey(fk => fk.ProfileId);
    }
}
