using RHS.Domain.Common;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Domain.Project.Entities;

public sealed class ProjectMediaEntity : Entity<ProjectMediaId>
{
    // Constructors
    internal ProjectMediaEntity() { } // For ORM

    private ProjectMediaEntity(ProjectMediaId id, ProjectId projectId, string filePath, string mediaType, int displayOrder) : base(id)
    {
        Id = id;
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;

        Created = DateTime.UtcNow;
        LastModified = DateTime.UtcNow;
    }

    public static Result<ProjectMediaEntity> Create(ProjectId projectId, string filePath, string mediaType, int displayOrder)
    {
        List<Error> errors = new List<Error>();

        if (projectId.Value == Guid.Empty)
            errors.Add(Errors.General.ValueIsRequired(nameof(projectId)));
        if (string.IsNullOrWhiteSpace(filePath))
            errors.Add(Errors.General.ValueIsRequired(nameof(filePath)));
        if (string.IsNullOrWhiteSpace(mediaType))
            errors.Add(Errors.General.ValueIsRequired(nameof(mediaType)));
        if (displayOrder < 0)
            errors.Add(Errors.General.ValueTooSmall(nameof(displayOrder), 0));

        if (errors.Any())
            return Result.Fail<ProjectMediaEntity>(errors);
        else
            return Result.Ok<ProjectMediaEntity>(new ProjectMediaEntity(ProjectMediaId.Create().Value, projectId, filePath, mediaType, displayOrder));
    }

    public Result Update(ProjectId projectId, string filePath, string mediaType, int displayOrder)
    {
        List<Error> errors = new List<Error>();

        if (projectId.Value == Guid.Empty)
            errors.Add(Errors.General.ValueIsRequired(nameof(projectId)));
        if (string.IsNullOrWhiteSpace(filePath))
            errors.Add(Errors.General.ValueIsRequired(nameof(filePath)));
        if (string.IsNullOrWhiteSpace(mediaType))
            errors.Add(Errors.General.ValueIsRequired(nameof(mediaType)));
        if (displayOrder < 0)
            errors.Add(Errors.General.ValueTooSmall(nameof(displayOrder), 0));

        if (errors.Any())
            return Result.Fail(errors);
            //throw new ArgumentException(string.Join("; ", errors.Select(e => e.Code), errors.Select(e => e.Message), errors.Select(e => e.StatusCode)));

        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;

        LastModified = DateTime.UtcNow;

        return Result.Ok();
    }

    public ProjectId ProjectId { get; private set; }
    public string FilePath { get; private set; }
    public string MediaType { get; private set; }
    public int DisplayOrder { get; private set; }

    // navigation properties
    public ProjectEntity Project { get; private set; }
}
