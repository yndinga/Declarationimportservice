using MediatR;
using System.Collections.Generic;
using DeclarationImportationService.Application.DTOs;

namespace DeclarationImportationService.Application.Queries
{
    public class GetAllCommandesQuery : IRequest<IEnumerable<CommandeDto>>
    {
    }
} 