using RHS.Application.CQRS.Command.Project;
using RHS.Application.CQRS.DTO.Resume.Command;
using RHS.Application.Data;
using RHS.Domain.Common.ValueObjects;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.Command.Resume;

public class CreateResumeCommand : ICommand<ResumeResponseDto>
{
    public CreateResumeCommand(string introduction, FullName fullName, Address address,
        Email email, string gitHubLink, string linkedInLink, 
        List<CreateProjectCommand>? projects)
    {
        Introduction = introduction;
        FullName = fullName;
        Address = address;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
        Projects = projects;
    }
    
    public string Introduction { get; }
    public FullName FullName { get; set; }
    public Address Address { get; set; }
    public Email Email { get; set; }
    public string GitHubLink { get; }
    public string LinkedInLink { get; }
    public List<CreateProjectCommand>? Projects { get; }
}