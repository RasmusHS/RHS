using RHS.Application.CQRS.DTO.Project.Command;
using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.Command.Project;

public class UpdateProjectCommand : ICommand<ProjectResponseDto>
{
    public UpdateProjectCommand(ProjectId id, ResumeId resumeId, string projectTitle, string description, string projectUrl, bool isFeatured, DateTime created, DateTime lastModified)
    {
        Id = id;
        ResumeId = resumeId;
        
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        
        Created = created;
        LastModified = lastModified;
    }

    public UpdateProjectCommand() { }
    
    public ProjectId Id { get; set; }
    public ResumeId ResumeId { get; set; }
    public string ProjectTitle { get; set; }
    public string Description { get; set; }
    public string ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}