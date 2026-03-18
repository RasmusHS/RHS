using FluentValidation;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;

public record CreateProjectMediaDto
{
    public CreateProjectMediaDto(Guid? projectId, string filePath, string mediaType, int displayOrder)
    {
        ProjectId = projectId;
        FilePath = filePath;
        MediaType = mediaType;
        DisplayOrder = displayOrder;
    }

    public CreateProjectMediaDto() { }

    public Guid? ProjectId { get; set; }
    public string FilePath { get; set; }
    public string MediaType { get; set; }
    public int DisplayOrder { get; set; }

    public class Validator : AbstractValidator<CreateProjectMediaDto>
    {
        public Validator()
        {
            //RuleFor(x => x.ProjectId).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(ProjectId)).Message);
            RuleFor(x => x.FilePath).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(FilePath)).Message);
            RuleFor(x => x.MediaType).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(MediaType)).Message);
            RuleFor(x => x.DisplayOrder).GreaterThanOrEqualTo(0).WithMessage(Errors.General.ValueTooSmall(nameof(DisplayOrder), 0).Message);
        }
    }
}
