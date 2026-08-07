namespace RHS.API.DTO;

public record ProfileResponseDto(string introduction, string firstName, string lastName,
        string street, string zipCode, string city, string email,
        string gitHubLink, string codebergLink, string linkedInLink, string photoPath,
        DateTime created, DateTime lastModified);

