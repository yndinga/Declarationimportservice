using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Application.Commands;
using MediatR;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuotDossierImportation.Application.Services
{
    public class LigneService : ILigneService
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public LigneService(
            ICommandeRepository repository, 
            IMapper mapper,
            IMediator mediator)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<IEnumerable<LignesCommandeDto>> GetAllLigneCommandesAsync()
        {
            var lignes = await _repository.GetAllLignesCommandesAsync();
            return _mapper.Map<IEnumerable<LignesCommandeDto>>(lignes);
        }

        public async Task<LignesCommandeDto> GetLigneCommandeByIdAsync(Guid id)
        {
            var ligne = await _repository.GetLigneCommandeByIdAsync(id);
            return _mapper.Map<LignesCommandeDto>(ligne);
        }

        public async Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneDto)
        {
            var command = _mapper.Map<CreateLignesCommandeCommand>(ligneDto);
            var ligneId = await _mediator.Send(command);
            
            var createdLigne = await _repository.GetLigneCommandeByIdAsync(ligneId);
            return _mapper.Map<LignesCommandeDto>(createdLigne);
        }

        public async Task<LignesCommandeDto> UpdateLigneCommandeAsync(LignesCommandeDto ligneDto)
        {
            var ligne = _mapper.Map<LignesCommande>(ligneDto);
            await _repository.UpdateLigneCommandeAsync(ligne);
            return _mapper.Map<LignesCommandeDto>(ligne);
        }

        public async Task DeleteLigneCommandeAsync(Guid id)
        {
            await _repository.DeleteLigneCommandeAsync(id);
        }
    }
}
