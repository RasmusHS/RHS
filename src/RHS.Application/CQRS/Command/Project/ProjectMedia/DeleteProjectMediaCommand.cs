using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Application.CQRS.Command.Project.ProjectMedia;

public class DeleteProjectMediaCommand : ICommand
{
    public DeleteProjectMediaCommand(ProjectMediaId id)
    {
        Id = id;
    }

    public DeleteProjectMediaCommand() { }

    public ProjectMediaId Id { get; set; }
}
