namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Constants;
using DeclarationImportationService.Domain.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class CreateLignesCommandeCommandHandler : ICommandHandler<CreateLignesCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IReferentielValidator _referentielValidator;
    private readonly ICommandeCurrencyCalculationService _currencyCalculationService;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateLignesCommandeCommandHandler> _logger;

    public CreateLignesCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IReferentielValidator referentielValidator,
        ICommandeCurrencyCalculationService currencyCalculationService,
        IMapper mapper,
        ILogger<CreateLignesCommandeCommandHandler> logger)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _referentielValidator = referentielValidator;
        _currencyCalculationService = currencyCalculationService;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateLignesCommandeCommand command, CancellationToken cancellationToken)
    {
        return await _repository.ExecuteInTransactionAsync(async () =>
        {
            _logger.LogInformation("Debut de la creation de la ligne de commande pour la commande {CommandeId}", command.CommandeId);

            var commande = await _repository.GetByIdWithDetailsAsync(command.CommandeId);
            if (commande == null)
            {
                _logger.LogError("Commande non trouvee avec l'ID {CommandeId}", command.CommandeId);
                throw new NotFoundException("Commande", command.CommandeId);
            }

            var dossier = await _dossierRepository.GetByIdAsync(commande.DossierId);
            if (dossier != null && (dossier.Etat == DossierEtatCodes.SoumisLegacy || dossier.Etat == DossierEtatCodes.ModificationSoumiseLegacy))
            {
                _logger.LogWarning("Dossier {DossierId} deja dans le circuit de signature - impossible d'ajouter des lignes", commande.DossierId);
                throw new InvalidOperationException("Ce dossier est deja soumis. Impossible d'ajouter des lignes de commande.");
            }

            var nombreLignesExistantes = commande.LignesCommandes.Count;
            var nextNoLigne = nombreLignesExistantes + 1;

            await ValidateAndApplyPositionTarifaireAsync(command, dossier?.Regime, cancellationToken);
            command.ValeurFCFA = await _currencyCalculationService.CalculateAmountAsync(
                commande.Devise,
                command.ValeurDevise,
                cancellationToken);

            var ligneCommande = _mapper.Map<LignesCommande>(command);
            ligneCommande.NoLigne = nextNoLigne;

            await _repository.AddLigneCommandeAsync(ligneCommande);

            _logger.LogInformation(
                "Ligne de commande creee avec succes. ID : {LigneId}, NoLigne : {NoLigne}",
                ligneCommande.ID,
                ligneCommande.NoLigne);

            return ligneCommande.ID;
        });
    }

    private async Task ValidateAndApplyPositionTarifaireAsync(CreateLignesCommandeCommand command, string? dossierRegime, CancellationToken cancellationToken)
    {
        command.PositionTarifaire = command.PositionTarifaire?.Trim() ?? string.Empty;
        if (command.PositionTarifaire.Length != 11)
        {
            throw new ValidationException("La position tarifaire doit contenir exactement 11 caracteres.");
        }

        var position = await _referentielValidator.GetPositionTarifaireInfoAsync(command.PositionTarifaire, cancellationToken);
        if (position == null)
        {
            throw new ValidationException($"La position tarifaire '{command.PositionTarifaire}' n'existe pas dans le referentiel.");
        }

        EnsurePositionCompatibleWithRegime(command.PositionTarifaire, position.Regime, dossierRegime);

        if (string.IsNullOrWhiteSpace(position.UniteStatistiqueCode))
        {
            throw new ValidationException($"La position tarifaire '{command.PositionTarifaire}' n'a pas d'unite statistique rattachee.");
        }

        var expectedUnit = position.UniteStatistiqueCode.Trim().ToUpperInvariant();
        var receivedUnit = command.UniteStatistique?.Trim().ToUpperInvariant();

        if (!string.IsNullOrWhiteSpace(receivedUnit) && receivedUnit != expectedUnit)
        {
            throw new ValidationException($"L'unite statistique '{command.UniteStatistique}' ne correspond pas a la position tarifaire '{command.PositionTarifaire}'. Unite attendue : '{expectedUnit}'.");
        }

        command.UniteStatistique = expectedUnit;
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




