using MediatR;
using System.Collections.Generic;
using GuotDossierImportation.Application.DTOs;

namespace GuotDossierImportation.Application.Queries
{
    public class GetAllCommandesQuery : IRequest<IEnumerable<CommandeDto>>
    {
    }
} 