using RHS.Application.CQRS.DTO.Resume.Command;
using RHS.Application.Data;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.Command.Resume;

public class UpdateResumeCommand : ICommand<ResumeResponseDto>
{
    public UpdateResumeCommand(ResumeId id, string introduction, FullName fullName, 
        Address address, Email email, string gitHubLink, string linkedInLink, 
        DateTime created, DateTime lastModified)
    {
        Id = id;
        Introduction = introduction;
        FullName = fullName;
        Address = address;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
        
        Created = created;
        LastModified = lastModified;
    }

    public UpdateResumeCommand() { }
    
    public ResumeId Id { get; set; }
    public string Introduction { get; set; }
    public FullName FullName { get; set; }
    public Address Address { get; set; }
    public Email Email { get; set; }
    public string GitHubLink { get; set; }
    public string LinkedInLink { get; set; }
    public DateTime Created { get; set; }
    public DateTime LastModified { get; set; }
}