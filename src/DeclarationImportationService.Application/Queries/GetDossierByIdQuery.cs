using MediatR;
using DeclarationImportationService.Application.DTOs;
using System;

namespace DeclarationImportationService.Application.Queries
{
    public class GetDossierByIdQuery : IRequest<DossierDto>
    {
        public Guid Id { get; }

        public GetDossierByIdQuery(Guid id)
        {
            Id = id;
        }
    }
} 