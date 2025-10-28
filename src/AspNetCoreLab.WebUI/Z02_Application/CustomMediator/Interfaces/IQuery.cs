namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;

public interface IQuery<out TResponse> : IRequest<TResponse> { }