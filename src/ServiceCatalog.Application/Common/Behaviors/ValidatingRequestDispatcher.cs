using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using ServiceCatalog.Application.Common.Dispatching;

namespace ServiceCatalog.Application.Common.Behaviors;

/// <summary>
/// Runs FluentValidation for the request type (if registered) before delegating to the inner dispatcher.
/// </summary>
public sealed class ValidatingRequestDispatcher(IServiceProvider serviceProvider, IRequestDispatcher inner)
    : IRequestDispatcher
{
    public async Task<TResponse> SendAsync<TResponse>(
        IRequest<TResponse> request,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var requestType = request.GetType();
        var validatorType = typeof(IValidator<>).MakeGenericType(requestType);
        var validatorObj = serviceProvider.GetService(validatorType);
        if (validatorObj is null)
            return await inner.SendAsync(request, cancellationToken).ConfigureAwait(false);

        dynamic validator = validatorObj;
        dynamic context = Activator.CreateInstance(
                              typeof(ValidationContext<>).MakeGenericType(requestType),
                              request)
                          ?? throw new InvalidOperationException("Could not create ValidationContext.");

        dynamic validationResult = await validator.ValidateAsync(context, cancellationToken);
        if (!(bool)validationResult.IsValid)
            throw new ValidationException((IEnumerable<FluentValidation.Results.ValidationFailure>)validationResult.Errors);

        return await inner.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}
