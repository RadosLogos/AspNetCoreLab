using AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;
using System.Reflection;

namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Implementations;



public class Mediator : IMediator
{
    private readonly IServiceProvider _serviceProvider;

    public Mediator(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        Type requestType = request.GetType();
        Type responseType = typeof(TResponse);
        Type handlerInterfaceType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);

        object handlerInstance = _serviceProvider.GetRequiredService(handlerInterfaceType);
        MethodInfo handleMethod = handlerInterfaceType.GetMethod(
            "Handle", 
            new[] { requestType, typeof(CancellationToken) });

        if (handleMethod == null)
        {
            throw new InvalidOperationException(
                $"Handle method not found on handler type {handlerInterfaceType.Name} " +
                $"with signature Handle({requestType.Name}, CancellationToken). " +
                $"Ensure your IRequestHandler implementation matches this signature."
            );
        }

        RequestHandlerDelegate<TResponse> coreHandlerDelegate = async () =>
        {
            Task<TResponse> resultTask = (Task<TResponse>)handleMethod.Invoke(
                handlerInstance, 
                new object[] { request, cancellationToken });
            return await resultTask;
        };

        RequestHandlerDelegate<TResponse> next = coreHandlerDelegate;

        var pipelineBehaviors = _serviceProvider
            .GetServices(typeof(IPipelineBehavior<,>).MakeGenericType(requestType, responseType))
            .Cast<IPipelineBehavior<IRequest<TResponse>, TResponse>>()
            .ToList();

        foreach (var behavior in pipelineBehaviors.AsEnumerable().Reverse())
        {
            var capturedBehavior = behavior;
            next = () => capturedBehavior.Handle(request, next, cancellationToken);
        }

        return await next();
    }
}
