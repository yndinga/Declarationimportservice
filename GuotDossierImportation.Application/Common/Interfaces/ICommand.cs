using MediatR;

namespace GuotDossierImportation.Application.Common.Interfaces;

public interface ICommand<TResponse> : IRequest<TResponse>
{
} 