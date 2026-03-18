using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Application.CQRS.Command.Project.ProjectMedia;

public class UpdateProjectMediaCommand : ICommand<ProjectMediaResponseDto>
{
    public UpdateProjectMediaCommand(ProjectMediaId id, ProjectId projectId, string filePath, string mediaType, int displayOrder, DateTime created, DateTime lastModified)
    {
        Id = id;
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;

        Created = created;
        LastModified = lastModified;
    }

    public UpdateProjectMediaCommand() { }

    public ProjectMediaId Id { get; set; }
    public ProjectId ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}
