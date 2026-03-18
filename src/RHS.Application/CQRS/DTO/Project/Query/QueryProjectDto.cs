using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.DTO.Project.Query;

public record QueryProjectDto 
{
    public QueryProjectDto(Guid id, Guid resumeId, string projectTitle, string description, string projectUrl, bool isFeatured, DateTime created, DateTime lastModified)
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

    public QueryProjectDto() { }
    
    public Guid Id { get; set; }
    public Guid ResumeId { get; set; }
    public string ProjectTitle { get; set; }
    public string Description { get; set; }
    public string ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public DateTime Created { get; protected set; }
    public DateTime LastModified { get; protected set; }
}