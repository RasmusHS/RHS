using RHS.Domain.Common;

namespace RHS.Application.Data;

public interface IDispatcher
{
    Task<Result<TResult>> Dispatch<TResult>(IQuery<TResult> query, CancellationToken cancellationToken = default);
    Task<Result> Dispatch(ICommand command, CancellationToken cancellationToken = default);
    Task<Result<TResult>> Dispatch<TResult>(ICommand<TResult> command, CancellationToken cancellationToken = default);
}