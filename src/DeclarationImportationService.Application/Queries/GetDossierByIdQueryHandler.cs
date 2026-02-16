using MediatR;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;
using AutoMapper;
using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace DeclarationImportationService.Application.Queries
{
    public class GetDossierByIdQueryHandler : IRequestHandler<GetDossierByIdQuery, DossierDto>
    {
        private readonly IDossierRepository _repository;
        private readonly IMapper _mapper;

        public GetDossierByIdQueryHandler(IDossierRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<DossierDto> Handle(GetDossierByIdQuery request, CancellationToken cancellationToken)
        {
            var dossier = await _repository.GetByIdAsync(request.Id, true);
            if (dossier == null)
                return null;

            // S'assurer que les commandes et leurs transports sont chargés
            foreach (var commande in dossier.Commandes)
            {
                await _repository.LoadTransportsAsync(commande);
            }

            return _mapper.Map<DossierDto>(dossier);
        }
    }
} 