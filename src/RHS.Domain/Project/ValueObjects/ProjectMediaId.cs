using RHS.Domain.Common;

namespace RHS.Domain.Project.ValueObjects;

public sealed class ProjectMediaId : ValueObject
{
    public Guid Value { get; }

    private ProjectMediaId(Guid value)
    {
        Value = value;
    }

    public static Result<ProjectMediaId> Create()
    {
        return Result.Ok<ProjectMediaId>(new ProjectMediaId(Guid.NewGuid()));
    }

    public static Result<ProjectMediaId> GetExisting(Guid value)
    {
        return Result.Ok<ProjectMediaId>(new ProjectMediaId(value));
    }

    protected override IEnumerable<object> GetEqualityComponents()
    {
        yield return Value;
    }
}
