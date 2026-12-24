using System.Threading;
using System.Threading.Tasks;

using RecipeBook.Api.Common.Errors;
using RecipeBook.Domain.Common;

namespace RecipeBook.Api.Common.Messaging;

internal static class DomainExceptionDecorator
{
    internal sealed class CommandHandler<TCommand>(ICommandHandler<TCommand> inner)
        : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public async Task<Result> Handle(TCommand command, CancellationToken cancellationToken)
        {
            try
            {
                return await inner.Handle(command, cancellationToken);
            }
            catch (DomainException exception)
            {
                return ToError(exception);
            }
        }
    }

    internal sealed class CommandHandler<TCommand, TResponse>(ICommandHandler<TCommand, TResponse> inner)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            try
            {
                return await inner.Handle(command, cancellationToken);
            }
            catch (DomainException exception)
            {
                return ToError(exception);
            }
        }
    }

    internal sealed class QueryHandler<TQuery, TResponse>(IQueryHandler<TQuery, TResponse> inner)
        : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken)
        {
            try
            {
                return await inner.Handle(query, cancellationToken);
            }
            catch (DomainException exception)
            {
                return ToError(exception);
            }
        }
    }

    private static Error ToError(DomainException exception) =>
        Error.Validation("Domain.RuleViolation", exception.Message);
}
