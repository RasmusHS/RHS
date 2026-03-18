using FluentValidation;
using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Project.Command;

public record UpdateProjectDto 
{
    public UpdateProjectDto(Guid id, Guid resumeId, string projectTitle, string description, string projectUrl, bool isFeatured, List<UpdateProjectMediaDto> media, DateTime created, DateTime lastModified)
    {
        Id = id;
        ResumeId = resumeId;
        
        ProjectTitle = projectTitle;
        Description = description;
        ProjectUrl = projectUrl;
        IsFeatured = isFeatured;
        Media = media;

        Created = created;
        LastModified = lastModified;
    }
    
    public UpdateProjectDto() { }
    
    public Guid Id { get; set; } // Project Id
    public Guid ResumeId { get; set; }
    public string ProjectTitle { get; set; }
    public string Description { get; set; }
    public string ProjectUrl { get; set; }
    public bool IsFeatured { get; set; }
    public List<UpdateProjectMediaDto> Media { get; set; }
    public DateTime Created { get; protected set; }
    public DateTime LastModified { get; protected set; }

    public class Validator : AbstractValidator<UpdateProjectDto>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Id)).Message);
            RuleFor(x => x.ResumeId).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ResumeId)).Message);
            RuleFor(x => x.ProjectTitle).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectTitle)).Message);
            RuleFor(x => x.Description).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Description)).Message);
            RuleFor(x => x.ProjectUrl).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectUrl)).Message);
            RuleForEach(x => x.Media).SetValidator(new UpdateProjectMediaDto.Validator());
        }
    }
}