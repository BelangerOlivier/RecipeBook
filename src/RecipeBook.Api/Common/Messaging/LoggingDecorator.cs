using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.Extensions.Logging;

using RecipeBook.Api.Common.Errors;

namespace RecipeBook.Api.Common.Messaging;

internal static class LoggingDecorator
{
    private const string Category = "RecipeBook.Api.Handlers";

    internal sealed class CommandHandler<TCommand>(
        ICommandHandler<TCommand> inner,
        ILoggerFactory loggerFactory)
        : ICommandHandler<TCommand>
        where TCommand : ICommand
    {
        public async Task<Result> Handle(TCommand command, CancellationToken cancellationToken)
        {
            var start = Stopwatch.GetTimestamp();
            var result = await inner.Handle(command, cancellationToken);
            Log(loggerFactory.CreateLogger(Category), NameOf<TCommand>(), result, start);
            return result;
        }
    }

    internal sealed class CommandHandler<TCommand, TResponse>(
        ICommandHandler<TCommand, TResponse> inner,
        ILoggerFactory loggerFactory)
        : ICommandHandler<TCommand, TResponse>
        where TCommand : ICommand<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken)
        {
            var start = Stopwatch.GetTimestamp();
            var result = await inner.Handle(command, cancellationToken);
            Log(loggerFactory.CreateLogger(Category), NameOf<TCommand>(), result, start);
            return result;
        }
    }

    internal sealed class QueryHandler<TQuery, TResponse>(
        IQueryHandler<TQuery, TResponse> inner,
        ILoggerFactory loggerFactory)
        : IQueryHandler<TQuery, TResponse>
        where TQuery : IQuery<TResponse>
    {
        public async Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken)
        {
            var start = Stopwatch.GetTimestamp();
            var result = await inner.Handle(query, cancellationToken);
            Log(loggerFactory.CreateLogger(Category), NameOf<TQuery>(), result, start);
            return result;
        }
    }

    // Logs "CreateEntity" rather than "Command"
    private static string NameOf<T>() => typeof(T).DeclaringType?.Name ?? typeof(T).Name;

    private static void Log(ILogger logger, string requestName, Result result, long start)
    {
        var elapsedMs = Stopwatch.GetElapsedTime(start).TotalMilliseconds;

        if (result.IsSuccess)
            logger.LogInformation("{Request} succeeded in {ElapsedMs:0.0} ms", requestName, elapsedMs);
        else
            logger.LogWarning("{Request} failed in {ElapsedMs:0.0} ms with {ErrorCode}: {ErrorMessage}",
                requestName, elapsedMs, result.Error.Code, result.Error.Message);
    }
}
