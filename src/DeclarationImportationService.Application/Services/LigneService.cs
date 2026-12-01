using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Constants;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Application.Common.Exceptions;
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
        private readonly IDossierRepository _dossierRepository;
        private readonly IReferentielValidator _referentielValidator;
        private readonly ICommandeCurrencyCalculationService _currencyCalculationService;
        private readonly IMapper _mapper;
        private readonly IMediator _mediator;
        private readonly ILogger<LigneService> _logger;

        public LigneService(
            ICommandeRepository repository, 
            IDossierRepository dossierRepository,
            IReferentielValidator referentielValidator,
            ICommandeCurrencyCalculationService currencyCalculationService,
            IMapper mapper,
            IMediator mediator,
            ILogger<LigneService> logger)
        {
            _repository = repository;
            _dossierRepository = dossierRepository;
            _referentielValidator = referentielValidator;
            _currencyCalculationService = currencyCalculationService;
            _mapper = mapper;
            _mediator = mediator;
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
            // Lire sans tracking pour éviter deux instances LignesCommande avec le même ID dans le DbContext.
            var existingLigne = await _repository.GetLigneCommandeByIdNoTrackingAsync(ligneDto.ID);
            if (existingLigne == null)
            {
                throw new DeclarationImportationService.Application.Common.Exceptions.NotFoundException($"Ligne de commande non trouvée avec l'ID : {ligneDto.ID}");
            }

            // Récupérer la commande parente sans tracking et sans sa collection LignesCommandes.
            var commandeId = ligneDto.CommandeId != Guid.Empty ? ligneDto.CommandeId : existingLigne.CommandeId;
            var commande = await _repository.GetByIdNoTrackingAsync(commandeId);
            if (commande == null)
            {
                throw new DeclarationImportationService.Application.Common.Exceptions.NotFoundException($"Commande non trouvée avec l'ID : {commandeId}");
            }

            var dossier = await _dossierRepository.GetByIdAsync(commande.DossierId);
            if (dossier != null && (dossier.Etat == DossierEtatCodes.SoumisLegacy || dossier.Etat == DossierEtatCodes.ModificationSoumiseLegacy))
            {
                throw new InvalidOperationException("Ce dossier est deja soumis. Impossible de modifier les lignes de commande.");
            }

            var positionTarifaireChanged = !string.Equals(
                (ligneDto.PositionTarifaire ?? string.Empty).Trim(),
                (existingLigne.PositionTarifaire ?? string.Empty).Trim(),
                StringComparison.OrdinalIgnoreCase);

            if (positionTarifaireChanged)
            {
                await ValidateAndApplyPositionTarifaireAsync(ligneDto, dossier?.Regime);
            }
            else
            {
                ligneDto.PositionTarifaire = existingLigne.PositionTarifaire;
                ligneDto.UniteStatistique = existingLigne.UniteStatistique;
            }

            ligneDto.ValeurFCFA = await _currencyCalculationService.CalculateAmountAsync(
                commande.Devise,
                ligneDto.ValeurDevise);

            var updatedLigne = new LignesCommande
            {
                ID = existingLigne.ID,
                NoLigne = existingLigne.NoLigne,
                CommandeId = commandeId,
                PositionTarifaire = ligneDto.PositionTarifaire,
                Designation = ligneDto.Designation,
                Marque = ligneDto.Marque,
                Colisage = ligneDto.Colisage,
                MasseBrute = ligneDto.MasseBrute,
                MasseNette = ligneDto.MasseNette,
                Volume = ligneDto.Volume,
                Quantite = ligneDto.Quantite,
                PrixUnitaire = ligneDto.PrixUnitaire,
                ValeurDevise = ligneDto.ValeurDevise,
                ValeurFCFA = ligneDto.ValeurFCFA,
                UniteStatistique = ligneDto.UniteStatistique,
                PaysOrigine = ligneDto.PaysOrigine,
                CreerLe = existingLigne.CreerLe,
                CreerPar = existingLigne.CreerPar,
                ModifierLe = DateTime.Now,
                ModifierPar = existingLigne.ModifierPar
            };

            await _repository.UpdateLigneCommandeAsync(updatedLigne);

            return _mapper.Map<LignesCommandeDto>(updatedLigne);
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
        }

        private async Task ValidateAndApplyPositionTarifaireAsync(
            LignesCommandeDto ligneDto,
            string? dossierRegime,
            bool validateUnitCompatibility = true)
        {
            ligneDto.PositionTarifaire = ligneDto.PositionTarifaire?.Trim() ?? string.Empty;
            if (ligneDto.PositionTarifaire.Length != 11)
            {
                throw new ValidationException("La position tarifaire doit contenir exactement 11 caracteres.");
            }

            var position = await _referentielValidator.GetPositionTarifaireInfoAsync(ligneDto.PositionTarifaire);
            if (position == null)
            {
                throw new ValidationException($"La position tarifaire '{ligneDto.PositionTarifaire}' n'existe pas dans le referentiel.");
            }

            EnsurePositionCompatibleWithRegime(ligneDto.PositionTarifaire, position.Regime, dossierRegime);

            if (string.IsNullOrWhiteSpace(position.UniteStatistiqueCode))
            {
                throw new ValidationException($"La position tarifaire '{ligneDto.PositionTarifaire}' n'a pas d'unite statistique rattachee.");
            }

            var expectedUnit = position.UniteStatistiqueCode.Trim().ToUpperInvariant();
            var receivedUnit = ligneDto.UniteStatistique?.Trim().ToUpperInvariant();

            if (validateUnitCompatibility && !string.IsNullOrWhiteSpace(receivedUnit) && receivedUnit != expectedUnit)
            {
                throw new ValidationException($"L'unite statistique '{ligneDto.UniteStatistique}' ne correspond pas a la position tarifaire '{ligneDto.PositionTarifaire}'. Unite attendue : '{expectedUnit}'.");
            }

            ligneDto.UniteStatistique = expectedUnit;
        }

        private static void EnsurePositionCompatibleWithRegime(string code, string? positionRegime, string? dossierRegime)
        {
            var regime = dossierRegime?.Trim().ToUpperInvariant();
            if (regime != "DI")
            {
                return;
            }

            var positionRegimes = (positionRegime ?? string.Empty)
                .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(value => value.ToUpperInvariant());

            if (!positionRegimes.Contains("DI"))
            {
                throw new ValidationException($"La position tarifaire '{code}' n'est pas autorisee pour une declaration DI.");
            }
        }
    }
}







