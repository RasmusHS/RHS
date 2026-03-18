using FluentValidation;
using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Project.Command;

public record CreateProjectDto
{
    public CreateProjectDto(Guid? resumeId, string projectTitle, string description, string projectUrl, bool isFeatured, List<CreateProjectMediaDto>? media)
    {
        ResumeId = resumeId;
        
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        Media = media;
    }

    public CreateProjectDto() { }
    
    public Guid? ResumeId { get; set; }
    public string ProjectTitle { get; set; }
    public string Description { get; set; }
    public string ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public List<CreateProjectMediaDto>? Media { get; set; }

    public class Validator : AbstractValidator<CreateProjectDto>
    {
        public Validator()
        {
            RuleFor(x => x.ProjectTitle).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectTitle)).Message);
            RuleFor(x => x.Description).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Description)).Message);
            RuleFor(x => x.ProjectUrl).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectUrl)).Message);
        }
    }
}