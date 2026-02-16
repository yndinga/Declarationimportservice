using MediatR;
using DeclarationImportationService.Application.DTOs;

namespace DeclarationImportationService.Application.Queries
{
    public class GetCommandeByIdQuery : IRequest<CommandeDto>
    {
        public Guid Id { get; set; }
    }
} 