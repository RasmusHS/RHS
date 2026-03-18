namespace RHS.Application.CQRS.DTO.Project.ProjectMedia.Query;

public record QueryProjectMediaDto
{
    public QueryProjectMediaDto(Guid id, Guid projectId, string filePath, string mediaType, int displayOrder, DateTime created, DateTime lastModified)
    {
        Id = id;
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;

        Created = created;
        LastModified = lastModified;
    }

    public QueryProjectMediaDto() { }

    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime Created { get; protected set; }
    public DateTime LastModified { get; protected set; }
}
