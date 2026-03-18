using FluentValidation;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;

public record DeleteProjectMediaDto
{
    public DeleteProjectMediaDto(Guid id)
    {
        Id = id;
    }

    public DeleteProjectMediaDto() { }

    public Guid Id { get; set; }

    public class Validator : AbstractValidator<DeleteProjectMediaDto>
    {
        public Validator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage(Errors.General.ValueIsRequired(nameof(Id)).Message);
        }
    }
}
