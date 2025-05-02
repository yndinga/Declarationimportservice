using MediatR;
using GuotDossierImportation.Application.DTOs;

namespace GuotDossierImportation.Application.Queries
{
    public class GetCommandeByIdQuery : IRequest<CommandeDto>
    {
        public Guid Id { get; set; }
    }
} 