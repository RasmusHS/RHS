using RHS.Domain.Common;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Project;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Domain.Resume;

public sealed class ResumeEntity : Entity<ResumeId>
{
    // Constructors
    internal ResumeEntity() { } // For ORM

    private ResumeEntity(ResumeId id, string introduction, FullName fullName, Address address, Email email, 
        string gitHubLink, string linkedInLink)
        : base(id)
    {
        Id = id;
        Introduction = introduction;
        FullName = fullName;
        Address = address;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
        
        Created = DateTime.UtcNow;
        LastModified = DateTime.UtcNow;
    }

    public static Result<ResumeEntity> Create(string introduction, FullName fullName, Address address, 
        Email email, string gitHubLink, string linkedInLink)
    {
        List<Error> errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(introduction))
            errors.Add(Errors.General.ValueIsRequired(nameof(introduction)));
        if (string.IsNullOrWhiteSpace(gitHubLink))
            errors.Add(Errors.General.ValueIsRequired(nameof(gitHubLink)));
        if (string.IsNullOrWhiteSpace(linkedInLink))
            errors.Add(Errors.General.ValueIsRequired(nameof(linkedInLink)));
        // Value objects will/should validate themselves

        if (errors.Any())
            return Result.Fail<ResumeEntity>(errors);
        else
            return Result.Ok<ResumeEntity>(new ResumeEntity(ResumeId.Create().Value, introduction, fullName, address, email, gitHubLink, linkedInLink));
    }

    public void AddProject(ProjectEntity project) // Consider removing
    {
        List<Error> errors = new List<Error>();
        // Value objects will/should validate themselves

        _projects.Add(project);
    }

    public Result AddRangeProjects(List<ProjectEntity> projects)
    {
        List<Error> errors = new List<Error>();

        if (projects.Count == 0)
            errors.Add(Errors.General.ValueIsRequired(nameof(projects)));
        // Value objects will/should validate themselves

        if (errors.Any())
            return Result.Fail(errors);
            //throw new ArgumentException(string.Join("; ", errors.Select(e => e.Code), errors.Select(e => e.Message), errors.Select(e => e.StatusCode)));

        _projects.AddRange(projects);

        return Result.Ok();
    }
    
    public Result Update(string introduction, FullName fullName, Address address, Email email, string gitHubLink, string linkedInLink)
    {
        List<Error> errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(introduction))
            errors.Add(Errors.General.ValueIsRequired(nameof(introduction)));
        if (string.IsNullOrWhiteSpace(gitHubLink))
            errors.Add(Errors.General.ValueIsRequired(nameof(gitHubLink)));
        if (string.IsNullOrWhiteSpace(linkedInLink))
            errors.Add(Errors.General.ValueIsRequired(nameof(linkedInLink)));
        // Value objects will/should validate themselves

        if (errors.Any())
            return Result.Fail(errors);
            //throw new ArgumentException(string.Join("; ", errors.Select(e => e.Code), errors.Select(e => e.Message), errors.Select(e => e.StatusCode)));

        Introduction = introduction;
        FullName = fullName;
        Address = address;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
        
        LastModified = DateTime.UtcNow;

        return Result.Ok();
    }
    
    // Properties
    public string Introduction { get; private set; }
    public FullName FullName { get; private set; }
    public Address Address { get; private set; }
    public Email Email { get; private set; }
    public string GitHubLink { get; private set; }
    public string LinkedInLink { get; private set; }
    
    // Navigation properties
    private readonly List<ProjectEntity> _projects = new();
    public IReadOnlyList<ProjectEntity> Projects => _projects.AsReadOnly(); // one-to-many
}