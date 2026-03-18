using RHS.Application.CQRS.DTO.Project.ProjectMedia.Command;
using RHS.Application.Data;
using RHS.Domain.Common;
using RHS.Domain.Common.ValueObjects;

namespace RHS.Application.CQRS.Command.Project.ProjectMedia.Handlers;

public class DeleteProjectMediaCommandHandler : ICommandHandler<DeleteProjectMediaCommand>
{
    //private readonly IProjectMediaRepository _projectMediaRepository;

    public DeleteProjectMediaCommandHandler(/*IProjectMediaRepository projectMediaRepository*/)
    {
        //_projectMediaRepository = projectMediaRepository;
    }

    public async Task<Result> Handle(DeleteProjectMediaCommand command, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();
        List<Error> errors = new List<Error>();
        try
        {

        }
        catch (Exception ex)
        {
            return Result.Fail<ProjectMediaResponseDto>(Errors.General.ExceptionThrown(ex.Message));
        }
    }
}
