using RHS.Domain.Common;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Project.Entities;
using RHS.Domain.Project.ValueObjects;
using RHS.Domain.Resume;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Domain.Project;

public sealed class ProjectEntity : Entity<ProjectId>
{
    internal ProjectEntity() { } // For ORM

    private ProjectEntity(ProjectId id, ResumeId resumeId, string projectTitle, string description, string projectUrl, bool isFeatured) : base(id)
    {
        Id = id;
        ResumeId = resumeId;
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        
        Created = DateTime.UtcNow;
        LastModified = DateTime.UtcNow;
    }
    
    public static Result<ProjectEntity> Create(ResumeId resumeId, string projectTitle, string description, string projectUrl, bool isFeatured)
    {
        List<Error> errors = new List<Error>();

        if (resumeId.Value == Guid.Empty)
            errors.Add(Errors.General.ValueIsRequired(nameof(resumeId)));
        if (string.IsNullOrWhiteSpace(projectTitle))
            errors.Add(Errors.General.ValueIsRequired(nameof(projectTitle)));
        if (string.IsNullOrWhiteSpace(description))
            errors.Add(Errors.General.ValueIsRequired(nameof(description)));
        if (string.IsNullOrWhiteSpace(projectUrl))
            errors.Add(Errors.General.ValueIsRequired(nameof(projectUrl)));

        if (errors.Any())
            return Result.Fail<ProjectEntity>(errors);
        else
            return Result.Ok<ProjectEntity>(new ProjectEntity(ProjectId.Create(), resumeId, projectTitle, description, projectUrl, isFeatured));
    }

    public Result Update(ResumeId resumeId, string projectTitle, string description, string projectUrl, bool isFeatured) // TODO: Change ResumeId to Guid and turn into it into ResumeId inside the method
    {
        List<Error> errors = new List<Error>();

        if (resumeId.Value == Guid.Empty)
            errors.Add(Errors.General.ValueIsRequired(nameof(resumeId)));
        if (string.IsNullOrWhiteSpace(projectTitle))
            errors.Add(Errors.General.ValueIsRequired(nameof(projectTitle)));
        if (string.IsNullOrWhiteSpace(description))
            errors.Add(Errors.General.ValueIsRequired(nameof(description)));
        if (string.IsNullOrWhiteSpace(projectUrl))
            errors.Add(Errors.General.ValueIsRequired(nameof(projectUrl)));

        if (errors.Any())
            return Result.Fail(errors);
            //throw new ArgumentException(string.Join("; ", errors.Select(e => e.Code), errors.Select(e => e.Message), errors.Select(e => e.StatusCode)));

        ResumeId = resumeId;
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        
        LastModified = DateTime.UtcNow;

        return Result.Ok();
    }

    public Result AddRangeMedia(List<ProjectMediaEntity> media)
    {
        List<Error> errors = new List<Error>();

        if (media.Count == 0)
            errors.Add(Errors.General.ValueIsRequired(nameof(media)));

        if (errors.Any())
            return Result.Fail(errors);

        _projectMedia.AddRange(media);

        return Result.Ok();
    }
    
    public ResumeId ResumeId { get; private set; }
    public string ProjectTitle { get; private set; }
    public string Description { get; private set; }
    public string ProjectUrl { get; private set; }
    public bool IsFeatured { get; private set; }
    
    // Navigation properties
    public ResumeEntity ResumeEntity { get; private set; }
    private readonly List<ProjectMediaEntity> _projectMedia = new();
    public IReadOnlyList<ProjectMediaEntity> ProjectMedia => _projectMedia.AsReadOnly(); // one-to-many
}