using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using RHS.Domain.Project;
using RHS.Domain.Project.Entities;
using RHS.Domain.Resume;

namespace RHS.Application.Data;

public interface IApplicationDbContext
{
    DatabaseFacade Database { get; }
    
    public DbSet<ResumeEntity> Resumes { get; set; }
    public DbSet<ProjectEntity> Projects { get; set; }
    public DbSet<ProjectMediaEntity> ProjectMedia { get; set; }

    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    void SaveChanges(CancellationToken cancellationToken = default);
}