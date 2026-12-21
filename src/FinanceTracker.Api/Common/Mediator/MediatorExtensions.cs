using System.Reflection;

namespace FinanceTracker.Api.Common.Mediator;

/// <summary>DI registration for the custom mediator.</summary>
public static class MediatorExtensions
{
    /// <summary>
    /// Registers <see cref="IMediator"/> and every <see cref="IRequestHandler{TRequest, TResponse}"/>
    /// found in <paramref name="assembly"/>. Handlers are scoped so they can use the scoped database context.
    /// </summary>
    public static IServiceCollection AddMediator(this IServiceCollection services, Assembly assembly)
    {
        services.AddScoped<IMediator, Mediator>();

        var handlers = assembly.GetTypes()
            .Where(type => type is { IsClass: true, IsAbstract: false, IsGenericTypeDefinition: false })
            .SelectMany(type => type.GetInterfaces()
                .Where(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IRequestHandler<,>))
                .Select(i => (Service: i, Implementation: type)));

        foreach (var (service, implementation) in handlers)
        {
            services.AddScoped(service, implementation);
        }

        return services;
    }
}
