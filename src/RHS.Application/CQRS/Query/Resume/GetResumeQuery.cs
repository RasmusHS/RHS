using RHS.Application.CQRS.DTO.Resume.Query;
using RHS.Application.Data;
using RHS.Domain.Resume.ValueObjects;

namespace RHS.Application.CQRS.Query.Resume;

public record GetResumeQuery : IQuery<QueryResumeDto>
{
    public GetResumeQuery(ResumeId id)
    {   
        Id = id;
    }
    
    public ResumeId Id { get; private set; }
}