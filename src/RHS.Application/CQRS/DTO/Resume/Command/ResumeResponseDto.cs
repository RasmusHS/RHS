using RHS.Application.CQRS.DTO.Project.Command;

namespace RHS.Application.CQRS.DTO.Resume.Command;

public record ResumeResponseDto
{
    public Guid Id { get; set; }
    public string Introduction { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Street { get; set; }
    public string ZipCode { get; set; }
    public string City { get; set; }
    public string Email { get; set; }
    public string GitHubLink { get; set; }
    public string LinkedInLink { get; set; }
    public List<ProjectResponseDto> Projects { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}
