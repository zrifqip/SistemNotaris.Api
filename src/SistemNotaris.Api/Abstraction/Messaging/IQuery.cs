using MediatR;

namespace SistemNotaris.Api.Abstraction.Messaging;

public interface IQuery<TResponse> : IRequest<Result<TResponse>>
{
}