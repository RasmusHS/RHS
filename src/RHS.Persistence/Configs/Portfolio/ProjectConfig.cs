using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using RHS.Domain.Portfolio;

namespace RHS.Persistence.Configs.Resume;

public class ProjectConfig : IEntityTypeConfiguration<ProjectEntity>
{
    public void Configure(EntityTypeBuilder<ProjectEntity> builder)
    {
        builder.HasKey(p => p.Id);

        builder.HasOne(p => p.ProfileEntity)
            .WithMany(r => r.Projects)
            .HasForeignKey(p => p.ProfileId);
    }
}
