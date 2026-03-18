using RHS.Application.CQRS.DTO.Project.ProjectMedia.Query;
using RHS.Application.Data;
using RHS.Domain.Common;

namespace RHS.Application.CQRS.Query.Project.ProjectMedia.Handlers;

public class GetAllProjectMediaByProjectQueryHandler : IQueryHandler<GetAllProjectMediaByProjectQuery, CollectionResponseBase<QueryProjectMediaDto>>
{
    //private readonly IProjectMediaRepository _projectMediaRepository;

    public GetAllProjectMediaByProjectQueryHandler(/*IProjectMediaRepository projectMediaRepository*/)
    {
        //_projectMediaRepository = projectMediaRepository;
    }

    public async Task<Result<CollectionResponseBase<QueryProjectMediaDto>>> Handle(GetAllProjectMediaByProjectQuery query, CancellationToken cancellationToken = default)
    {
        throw new NotImplementedException();

        try
        {
            List<QueryProjectMediaDto> media = new List<QueryProjectMediaDto>();



            return new CollectionResponseBase<QueryProjectMediaDto>()
            {
                Data = media
            };
        }
        catch (Exception ex) 
        {
            return Result.Fail<CollectionResponseBase<QueryProjectMediaDto>>(Errors.General.ExceptionThrown(ex.Message));
        }
    }
}
