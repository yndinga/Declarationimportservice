using MediatR;

namespace GuotDossierImportation.Application.Common.Interfaces;

public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
} 