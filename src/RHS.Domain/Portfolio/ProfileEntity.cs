namespace RHS.Domain.Portfolio;

public sealed class ProfileEntity
{
    // Constructors
    internal ProfileEntity() { } // For ORM

    private ProfileEntity(Guid id, string introduction,
        string firstName, string lastName,
        string street, string zipCode, string city,
        string email, string gitHubLink, string codebergLink, string linkedInLink, string photoPath)
    {
        Id = id;
        Introduction = introduction;
        FirstName = firstName;
        LastName = lastName;
        Street = street;
        ZipCode = zipCode;
        City = city;
        Email = email;
        GitHubLink = gitHubLink;
        CodebergLink = codebergLink;
        LinkedInLink = linkedInLink;
        PhotoPath = photoPath;

        var timestamp = DateTime.UtcNow;
        Created = timestamp;
        LastModified = timestamp;
    }

    public static ProfileEntity Create(string introduction, string firstName, string lastName,
        string street, string zipCode, string city,
        string email, string gitHubLink, string codebergLink, string linkedInLink, string photoPath)
    {
        return new ProfileEntity(Guid.NewGuid(), introduction, firstName, lastName, street, zipCode, city, email, gitHubLink, codebergLink, linkedInLink, photoPath);
    }

    public void AddProject(ProjectEntity project)
    {
        _projects.Add(project);
    }

    public void AddRangeProjects(List<ProjectEntity> projects)
    {
        _projects.AddRange(projects);
    }

    public void Update(string introduction, string firstName, string lastName,
        string street, string zipCode, string city,
        string email, string gitHubLink, string codebergLink, string linkedInLink, string photoPath)
    {
        Introduction = introduction;
        FirstName = firstName;
        LastName = lastName;
        Street = street;
        ZipCode = zipCode;
        City = city;
        Email = email;
        GitHubLink = gitHubLink;
        CodebergLink = codebergLink;
        LinkedInLink = linkedInLink;
        PhotoPath = photoPath;

        LastModified = DateTime.UtcNow;
    }

    // Properties
    public Guid Id { get; private set; }
    public string Introduction { get; private set; }
    public string FirstName { get; private set; }
    public string LastName { get; private set; }
    public string Street { get; private set; }
    public string ZipCode { get; private set; }
    public string City { get; private set; }
    public string Email { get; private set; }
    public string GitHubLink { get; private set; }
    public string CodebergLink { get; private set; }
    public string LinkedInLink { get; private set; }
    public string PhotoPath { get; private set; }
    public DateTime Created { get; private set; }
    public DateTime LastModified { get; private set; }

    // Navigation properties
    private readonly List<ProjectEntity> _projects = new();
    public IReadOnlyList<ProjectEntity> Projects => _projects.AsReadOnly(); // one-to-many
}
