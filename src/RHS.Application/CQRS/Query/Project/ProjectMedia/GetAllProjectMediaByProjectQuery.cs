using RHS.Application.CQRS.DTO.Project.ProjectMedia.Query;
using RHS.Application.Data;
using RHS.Domain.Project.ValueObjects;

namespace RHS.Application.CQRS.Query.Project.ProjectMedia;

public class GetAllProjectMediaByProjectQuery : IQuery<CollectionResponseBase<QueryProjectMediaDto>>
{
    public GetAllProjectMediaByProjectQuery(ProjectId projectId)
    {
        ProjectId = projectId;
    }

    public GetAllProjectMediaByProjectQuery() { }

    public ProjectId ProjectId { get; }
}
