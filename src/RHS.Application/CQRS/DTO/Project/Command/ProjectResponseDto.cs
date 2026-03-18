using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;

namespace RHS.Application.CQRS.DTO.Project.Command;

public record ProjectResponseDto
{
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string ProjectTitle { get; set; }
    public string Description { get; set; }
    public string ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public List<ProjectMediaResponseDto> Media { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}
