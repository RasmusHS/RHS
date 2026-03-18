using FluentValidation;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Resume.Command;

public record UpdateResumeDto 
{
    public UpdateResumeDto(Guid id, string introduction, string firstName, string lastName, 
        string street, string zipCode, string city, 
        string email, string gitHubLink, string linkedInLink, DateTime created, DateTime lastModified)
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
        LinkedInLink = linkedInLink;
        
        Created = created;
        LastModified = lastModified;
    }
    
    public UpdateResumeDto() { }
    
    public Guid Id { get; set; } // Resume Id
    public string Introduction { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string Street { get; set; }
    public string ZipCode { get; set; }
    public string City { get; set; }
    public string Email { get; set; }
    public string GitHubLink { get; set; }
    public string LinkedInLink { get; set; }
    public DateTime Created { get; protected set; }
    public DateTime LastModified { get; protected set; }

    public class Validator : AbstractValidator<UpdateResumeDto>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Id)).Message);
            RuleFor(x => x.Introduction).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Introduction)).Message);
            RuleFor(x => x.FirstName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(FirstName)).Message);
            RuleFor(x => x.LastName).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(LastName)).Message);
            RuleFor(x => x.Street).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Street)).Message);
            RuleFor(x => x.ZipCode).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ZipCode)).Message);
            RuleFor(x => x.City).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(City)).Message);
            RuleFor(x => x.Email).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Email)).Message);
            RuleFor(x => x.Created).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Created)).Message);
            RuleFor(x => x.LastModified).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(LastModified)).Message);
        }
    }
}