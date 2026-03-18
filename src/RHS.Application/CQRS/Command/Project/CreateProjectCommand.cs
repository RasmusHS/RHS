using RHS.Application.CQRS.Command.Project.ProjectMedia;
using RHS.Application.CQRS.DTO.Project.Command;
using RHS.Application.Data;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.Command.Project;

public class CreateProjectCommand : ICommand<ProjectResponseDto>
{
    public CreateProjectCommand(ResumeId? resumeId, string projectTitle, string description, string projectUrl, bool isFeatured, List<CreateProjectMediaCommand>? media)
    {
        ResumeId = resumeId;
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        Media = media;
    }

    public CreateProjectCommand() { }
    
    public ResumeId? ResumeId { get; set; }
    public string ProjectTitle { get; }
    public string Description { get; }
    public string ProjectUrl { get; }
    public bool IsFeatured { get; }
    public List<CreateProjectMediaCommand>? Media { get; }
}