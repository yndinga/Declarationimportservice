using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Application.Commands;
using GuotDossierImportation.Application.Common.Interfaces;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;

namespace GuotDossierImportation.Application.Services
{
    public class CommandeService : ICommandeService
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;

        public CommandeService(
            ICommandeRepository repository,
            IMapper mapper,
            IMediator mediator)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
        }

        public async Task<IEnumerable<CommandeDetailDto>> GetAllCommandesAsync()
        {
            var commandes = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CommandeDetailDto>>(commandes);
        }

        public async Task<CommandeDetailDto> GetCommandeByIdAsync(Guid id)
        {
            var commande = await _repository.GetByIdWithDetailsAsync(id);
            return _mapper.Map<CommandeDetailDto>(commande);
        }

        public async Task<CommandeDetailDto> CreateCommandeAsync(CreateCommandeDto commandeDto)
        {
            var commande = _mapper.Map<Commande>(commandeDto);
            var result = await _repository.AddAsync(commande);
            return _mapper.Map<CommandeDetailDto>(result);
        }

        public async Task<CommandeDetailDto> UpdateCommandeAsync(CommandeDetailDto commandeDto)
        {
            var commande = _mapper.Map<Commande>(commandeDto);
            await _repository.UpdateAsync(commande);
            await _repository.SaveChangesAsync();
            return commandeDto;
        }

        public async Task DeleteCommandeAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
            await _repository.SaveChangesAsync();
        }

        public async Task<CommandeDetailDto> GetCommandeByDossierAsync(Guid dossierId)
        {
            var commande = await _repository.GetByDossierAsync(dossierId);
            return _mapper.Map<CommandeDetailDto>(commande);
        }

        public async Task<LignesCommandeDto> GetLigneCommandeByIdAsync(Guid id)
        {
            var ligne = await _repository.GetLigneCommandeByIdAsync(id);
            return _mapper.Map<LignesCommandeDto>(ligne);
        }

        public async Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneCommandeDto)
        {
            var ligne = _mapper.Map<LignesCommande>(ligneCommandeDto);
            var result = await _repository.AddLigneCommandeAsync(ligne);
            return _mapper.Map<LignesCommandeDto>(result);
        }

        public async Task<LignesCommandeDto> UpdateLigneCommandeAsync(LignesCommandeDto ligneCommandeDto)
        {
            var ligne = _mapper.Map<LignesCommande>(ligneCommandeDto);
            await _repository.UpdateLigneCommandeAsync(ligne);
            await _repository.SaveChangesAsync();
            return ligneCommandeDto;
        }

        public async Task DeleteLigneCommandeAsync(Guid id)
        {
            await _repository.DeleteLigneCommandeAsync(id);
            await _repository.SaveChangesAsync();
        }
    }
} 