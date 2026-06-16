using FluentValidation;
using MediatR;

namespace DeviceRegistry.Application.Behaviors;

public class ValidationBehavior<TRequest, TResponse>
    : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;

    public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
    {
        _validators = validators;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        var context = new ValidationContext<TRequest>(request);

        //run all validators against the request
        var failures = _validators
            .Select(v => v.Validate(context))        // run each validator
            .SelectMany(result => result.Errors)     // collect all errors
            .Where(error => error != null)           // remove nulls
            .ToList();

        // collect failures,if any failures → throw ValidationException
        if (failures.Any())
            throw new ValidationException(failures);

        //Otherwise continue to handler
        return await next();

    }
}