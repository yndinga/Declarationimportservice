using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Application.Commands;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;

namespace DeclarationImportationService.Application.Services
{
    public class LigneService : ILigneService
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ICurrencyConversionService _currencyService;
        private readonly ILogger<LigneService> _logger;

        public LigneService(
            ICommandeRepository repository, 
            IMapper mapper,
            IMediator mediator,
            ICurrencyConversionService currencyService,
            ILogger<LigneService> logger)
        {
            _repository = repository;
            _mapper = mapper;
            _mediator = mediator;
            _currencyService = currencyService;
            _logger = logger;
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
            // Récupérer la ligne existante pour obtenir le CommandeId
            var existingLigne = await _repository.GetLigneCommandeByIdAsync(ligneDto.ID);
            if (existingLigne == null)
            {
                throw new DeclarationImportationService.Application.Common.Exceptions.NotFoundException($"Ligne de commande non trouvée avec l'ID : {ligneDto.ID}");
            }

            // Récupérer la commande parente pour obtenir le code de la devise
            var commande = await _repository.GetByIdWithDetailsAsync(existingLigne.CommandeId);
            if (commande == null)
            {
                throw new DeclarationImportationService.Application.Common.Exceptions.NotFoundException($"Commande non trouvée avec l'ID : {existingLigne.CommandeId}");
            }

            var ligne = _mapper.Map<LignesCommande>(ligneDto);

            // ========== RECALCUL DE ValeurFCFA ==========
            // Si ValeurDevise a changé ou si la devise de la commande a changé, recalculer ValeurFCFA
            // Flux identique à la création :
            // 1. Utiliser le CODE de la devise de la Commande parente (commande.Devise)
            // 2. Le service de conversion traduit le code en DeviseId et cherche dans TauxDeChange
            // 3. Le service retourne le taux le plus récent (ValideDe <= DateActuelle)
            // 4. Calculer : ValeurFCFA = ValeurDevise * TauxDeChange
            if (ligne.ValeurDevise.HasValue && ligne.ValeurDevise.Value > 0)
            {
                try
                {
                    var codeDevise = commande.Devise;
                    var valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(
                        codeDevise,
                        ligne.ValeurDevise.Value
                    );
                    ligne.ValeurFCFA = valeurFCFA;
                    _logger.LogInformation(
                        "ValeurFCFA recalculée pour la ligne {LigneId}: {ValeurDevise} {CodeDevise} = {ValeurFCFA} FCFA",
                        ligne.ID,
                        ligne.ValeurDevise.Value,
                        codeDevise,
                        valeurFCFA
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex,
                        "Erreur lors du recalcul de ValeurFCFA pour la devise {CodeDevise}. La ligne sera mise à jour sans ValeurFCFA.",
                        commande.Devise);
                    // Continuer sans ValeurFCFA pour ne pas bloquer la mise à jour
                    ligne.ValeurFCFA = null;
                }
            }
            else
            {
                // Si ValeurDevise est null ou 0, mettre ValeurFCFA à null
                ligne.ValeurFCFA = null;
            }

            await _repository.UpdateLigneCommandeAsync(ligne);

            // Les totaux de la commande (MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume) 
            // sont calculés automatiquement par le trigger SQL trg_UpdateCommandeTotals

            return _mapper.Map<LignesCommandeDto>(ligne);
        }

        public async Task DeleteLigneCommandeAsync(Guid id)
        {
            // Récupérer la ligne existante pour obtenir le CommandeId avant la suppression
            var existingLigne = await _repository.GetLigneCommandeByIdAsync(id);
            if (existingLigne == null)
            {
                throw new DeclarationImportationService.Application.Common.Exceptions.NotFoundException($"Ligne de commande non trouvée avec l'ID : {id}");
            }

            // Supprimer la ligne
            await _repository.DeleteLigneCommandeAsync(id);

            // Les totaux de la commande sont calculés automatiquement par le trigger SQL
            // Pas besoin de recalculer manuellement
        }
    }
}
