using FluentValidation;
using RHS.Application.CQRS.DTO.Project.Command;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Resume.Command;

public record CreateResumeDto 
{
    /// <summary>
    /// Constructor with projects
    /// </summary>
    /// <param name="introduction"></param>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    /// <param name="street"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="email"></param>
    /// <param name="gitHubLink"></param>
    /// <param name="linkedInLink"></param>
    /// <param name="projects"></param>
    public CreateResumeDto(string introduction, string firstName, string lastName, 
        string street, string zipCode, string city, 
        string email, string gitHubLink, string linkedInLink, List<CreateProjectDto>? projects)
    {
        Introduction = introduction;
        FirstName = firstName;
        LastName = lastName;
        Street = street;
        ZipCode = zipCode;
        City = city;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
        
        Projects = projects;
    }
    
    /// <summary>
    /// Constructor without projects
    /// </summary>
    /// <param name="introduction"></param>
    /// <param name="firstName"></param>
    /// <param name="lastName"></param>
    /// <param name="street"></param>
    /// <param name="zipCode"></param>
    /// <param name="city"></param>
    /// <param name="email"></param>
    /// <param name="gitHubLink"></param>
    /// <param name="linkedInLink"></param>
    public CreateResumeDto(string introduction, string firstName, string lastName, 
        string street, string zipCode, string city, 
        string email, string gitHubLink, string linkedInLink)
    {
        Introduction = introduction;
        FirstName = firstName;
        LastName = lastName;
        Street = street;
        ZipCode = zipCode;
        City = city;
        Email = email;
        GitHubLink = gitHubLink;
        LinkedInLink = linkedInLink;
    }

    public CreateResumeDto() { }
    
    public string Introduction { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Street { get; set; }
    public string ZipCode { get; set; }
    public string City { get; set; }
    public string Email { get; set; }
    public string GitHubLink { get; set; }
    public string LinkedInLink { get; set; }
    public List<CreateProjectDto>? Projects { get; set; }

    public class Validator : AbstractValidator<CreateResumeDto>
    {
        public Validator(bool containsProjects)
        {
            if (containsProjects == true)
            {
                RuleFor(x => x.Introduction).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Introduction)).Message);
                RuleFor(x => x.FirstName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(FirstName)).Message);
                RuleFor(x => x.LastName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(LastName)).Message);
                RuleFor(x => x.Street).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Street)).Message);
                RuleFor(x => x.ZipCode).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ZipCode)).Message);
                RuleFor(x => x.City).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(City)).Message);
                RuleFor(x => x.Email).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Email)).Message);
                RuleForEach(x => x.Projects).SetValidator(new CreateProjectDto.Validator());
            }
            else
            {
                RuleFor(x => x.Introduction).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Introduction)).Message);
                RuleFor(x => x.FirstName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(FirstName)).Message);
                RuleFor(x => x.LastName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(LastName)).Message);
                RuleFor(x => x.Street).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Street)).Message);
                RuleFor(x => x.ZipCode).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ZipCode)).Message);
                RuleFor(x => x.City).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(City)).Message);
                RuleFor(x => x.Email).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Email)).Message);
            }
        }
    }
}