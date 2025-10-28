using AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Common;

namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;

//public interface IRequest { }

public interface IRequest : IRequest<Unit> { }
public interface IRequest<out TResponse> { }
