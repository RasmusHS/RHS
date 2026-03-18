using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Application.CQRS.Command.Project.ProjectMedia;

public class CreateProjectMediaCommand : ICommand<ProjectMediaResponseDto>
{
    public CreateProjectMediaCommand(ProjectId projectId, string filePath, string mediaType, int displayOrder)
    {
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;
    }

    public CreateProjectMediaCommand() { }

    public ProjectId ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }
}
