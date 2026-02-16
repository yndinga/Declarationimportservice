using MediatR;

namespace DeclarationImportationService.Application.Common.Interfaces;

public interface ICommand<TResponse> : IRequest<TResponse>
{
} 