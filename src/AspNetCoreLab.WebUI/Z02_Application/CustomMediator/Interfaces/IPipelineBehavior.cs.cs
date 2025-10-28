namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;

public interface IPipelineBehavior<in TRequest, TResponse>
    where TRequest : IRequest<TResponse> // Constrain TRequest to be any IRequest
{
    Task<TResponse> Handle(
        TRequest request, 
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken);
}
