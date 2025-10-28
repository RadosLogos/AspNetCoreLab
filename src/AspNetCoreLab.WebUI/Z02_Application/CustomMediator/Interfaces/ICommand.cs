using AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Common;

namespace AspNetCoreLab.WebUI.Z02_Application.CustomMediator.Interfaces;

//public interface ICommand : IRequest<CustomUnit> { }

//public interface ICommand<TResult> : IRequest<TResult> { }

public interface ICommand<out TResponse> : IRequest<TResponse> { }
public interface ICommand : ICommand<Unit> { }