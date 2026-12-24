using System;

using Microsoft.Extensions.DependencyInjection;

using RecipeBook.Api.Common.Endpoints;
using RecipeBook.Api.Common.Messaging;

namespace RecipeBook.Api.Common;

public static class FeaturesRegistrations
{
    public static IServiceCollection AddFeatures(this IServiceCollection services)
    {
        services.Scan(scan => scan
            .FromAssemblyOf<IEndpoint>()
            .AddClasses(c => c.AssignableTo(typeof(IQueryHandler<,>)).Where(IsConcrete), publicOnly: false)
                .AsImplementedInterfaces().WithScopedLifetime()
            .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<>)).Where(IsConcrete), publicOnly: false)
                .AsImplementedInterfaces().WithScopedLifetime()
            .AddClasses(c => c.AssignableTo(typeof(ICommandHandler<,>)).Where(IsConcrete), publicOnly: false)
                .AsImplementedInterfaces().WithScopedLifetime()
            .AddClasses(c => c.AssignableTo<IEndpoint>(), publicOnly: false)
                .As<IEndpoint>().WithSingletonLifetime());

        services.TryDecorate(typeof(IQueryHandler<,>), typeof(DomainExceptionDecorator.QueryHandler<,>));
        services.TryDecorate(typeof(ICommandHandler<>), typeof(DomainExceptionDecorator.CommandHandler<>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(DomainExceptionDecorator.CommandHandler<,>));

        services.TryDecorate(typeof(IQueryHandler<,>), typeof(LoggingDecorator.QueryHandler<,>));
        services.TryDecorate(typeof(ICommandHandler<>), typeof(LoggingDecorator.CommandHandler<>));
        services.TryDecorate(typeof(ICommandHandler<,>), typeof(LoggingDecorator.CommandHandler<,>));

        return services;
    }

    private static bool IsConcrete(Type type) => !type.IsGenericTypeDefinition; // Exclude decorators
}
