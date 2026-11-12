namespace RHS.Domain.Portfolio;

public sealed class ProjectEntity
{
    internal ProjectEntity() { } // For ORM

    private ProjectEntity(Guid id, Guid profileId, string title, string description, string url, string demoGifPath, bool isFeatured)
    {
        Id = id;
        ProfileId = profileId;
        Title = title;
        Description = description;
        Url = url;
        DemoGifPath = demoGifPath;
        IsFeatured = isFeatured;

        var timestamp = DateTime.UtcNow;
        Created = timestamp;
        LastModified = timestamp;
    }

    public static ProjectEntity Create(Guid profileId, string title, string description, string url, string demoGifPath, bool isFeatured)
    {
        return new ProjectEntity(Guid.NewGuid(), profileId, title, description, url, demoGifPath, isFeatured);
    }

    public void Update(Guid profileId, string title, string description, string url, string demoGifPath, bool isFeatured)
    {
        ProfileId = profileId;
        Title = title;
        Description = description;
        Url = url;
        DemoGifPath = demoGifPath;
        IsFeatured = isFeatured;

        LastModified = DateTime.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid ProfileId { get; private set; }
    public string Title { get; private set; }
    public string Description { get; private set; }
    public string Url { get; private set; }
    public string DemoGifPath { get; private set; }
    public bool IsFeatured { get; private set; }
    public DateTime Created { get; private set; }
    public DateTime LastModified { get; private set; }

    // navigation properties
    public ProfileEntity ProfileEntity { get; private set; }
}
