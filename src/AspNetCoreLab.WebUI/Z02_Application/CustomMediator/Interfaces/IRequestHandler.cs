namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;

public interface IRequestHandler<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
