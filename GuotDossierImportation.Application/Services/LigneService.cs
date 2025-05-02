using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GuotDossierImportation.Application.Services
{
    public class LigneService : ILigneService
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;

        public LigneService(ICommandeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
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

        public async Task<LignesCommandeDto> CreateLigneCommandeAsync(LignesCommandeDto ligneDto)
        {
            var ligne = _mapper.Map<LignesCommande>(ligneDto);
            var createdLigneCommande = await _repository.AddLigneCommandeAsync(ligne);
            return _mapper.Map<LignesCommandeDto>(createdLigneCommande);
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
