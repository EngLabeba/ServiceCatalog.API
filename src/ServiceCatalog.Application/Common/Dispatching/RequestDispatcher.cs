using Microsoft.Extensions.DependencyInjection;

namespace ServiceCatalog.Application.Common.Dispatching;

/// <summary>
/// Resolves <see cref="IRequestHandler{TRequest,TResponse}"/> from DI and invokes it.
/// </summary>
public sealed class RequestDispatcher(IServiceProvider serviceProvider) : IRequestDispatcher
{
    public async Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, typeof(TResponse));
        dynamic handler = serviceProvider.GetRequiredService(handlerType);
        return await handler.HandleAsync((dynamic)request!, cancellationToken).ConfigureAwait(false);
    }
}
