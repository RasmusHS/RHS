namespace RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;

public record ProjectMediaResponseDto
{
    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}
