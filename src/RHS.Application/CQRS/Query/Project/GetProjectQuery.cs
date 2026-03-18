using RHS.Application.CQRS.DTO.Project.Query;
using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Application.CQRS.Query.Project;

public class GetProjectQuery : IQuery<QueryProjectDto>
{
    public GetProjectQuery(ProjectId id)
    {   
        Id = id;
    }
    
    public ProjectId Id { get; private set; }
}