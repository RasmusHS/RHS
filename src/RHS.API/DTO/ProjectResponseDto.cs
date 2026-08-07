namespace RHS.API.DTO;

public record ProjectResponseDto(Guid profileId, string title, string description, string url,
    string demoGifPath, bool isFeatured, DateTime created, DateTime lastModified);

