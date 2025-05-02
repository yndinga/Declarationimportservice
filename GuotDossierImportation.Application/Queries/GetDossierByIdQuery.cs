using MediatR;
using GuotDossierImportation.Application.DTOs;
using System;

namespace GuotDossierImportation.Application.Queries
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