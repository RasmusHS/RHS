using FluentValidation;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;

public record UpdateProjectMediaDto
{
    public UpdateProjectMediaDto(Guid id, Guid projectId, string filePath, string mediaType, int displayOrder, DateTime created, DateTime lastModified)
    {
        Id = id;
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;

        Created = created;
        LastModified = lastModified;
    }

    public UpdateProjectMediaDto() { }

    public Guid Id { get; set; }
    public Guid ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }
    public DateTime Created { get; protected set; }
    public DateTime LastModified { get; protected set; }

    public class Validator : AbstractValidator<UpdateProjectMediaDto>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Id)).Message);
            RuleFor(x => x.ProjectId).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectId)).Message);
            RuleFor(x => x.FilePath).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(FilePath)).Message);
            RuleFor(x => x.MediaType).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(MediaType)).Message);
            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0).WithMessage(Errors.General.ValueTooSmall(nameof(DisplayOrder), 0).Message);
        }
    }
}
