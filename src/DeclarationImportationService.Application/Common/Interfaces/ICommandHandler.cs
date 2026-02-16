using MediatR;

namespace DeclarationImportationService.Application.Common.Interfaces;

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
} 