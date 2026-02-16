namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

public class CreateLignesCommandeCommandHandler : ICommandHandler<CreateLignesCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateLignesCommandeCommandHandler> _logger;
    private readonly ICurrencyConversionService _currencyService;

    public CreateLignesCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IMapper mapper,
        ILogger<CreateLignesCommandeCommandHandler> logger,
        ICurrencyConversionService currencyService)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _mapper = mapper;
        _logger = logger;
        _currencyService = currencyService;
    }

    public async Task<Guid> Handle(CreateLignesCommandeCommand command, CancellationToken cancellationToken)
    {
        return await _repository.ExecuteInTransactionAsync(async () =>
        {
            _logger.LogInformation("Début de la création de la ligne de commande pour la commande {CommandeId}", command.CommandeId);

            var commande = await _repository.GetByIdWithDetailsAsync(command.CommandeId);
            if (commande == null)
            {
                _logger.LogError("Commande non trouvée avec l'ID {CommandeId}", command.CommandeId);
                throw new NotFoundException("Commande", command.CommandeId);
            }

            // Validation: Si le dossier est en état 79 (soumis), on ne peut plus ajouter de lignes
            var dossier = await _dossierRepository.GetByIdAsync(commande.DossierId);
            if (dossier != null && dossier.Etat == 79)
            {
                _logger.LogWarning("Dossier {DossierId} déjà soumis (état 79) - impossible d'ajouter des lignes", commande.DossierId);
                throw new InvalidOperationException("Ce dossier est déjà soumis. Impossible d'ajouter des lignes de commande.");
            }

            // Compter le nombre de lignes existantes pour cette commande
            var nombreLignesExistantes = commande.LignesCommandes.Count;
            _logger.LogInformation("Nombre de lignes existantes pour la commande {CommandeId} : {Count}", command.CommandeId, nombreLignesExistantes);

            // Le NoLigne sera le nombre de lignes existantes + 1
            var nextNoLigne = nombreLignesExistantes + 1;
            _logger.LogInformation("Nouveau numéro de ligne : {NoLigne}", nextNoLigne);

            var ligneCommande = _mapper.Map<LignesCommande>(command);
            ligneCommande.NoLigne = nextNoLigne;

            // ========== CALCUL DE ValeurFCFA ==========
            // Flux : 
            // 1. La Commande stocke le CODE de la devise (ex: EUR, USD, XOF) dans commande.Devise
            // 2. Lors de l'insertion d'une LignesCommande, on fournit ValeurDevise
            // 3. On récupère le code de la devise depuis la Commande parente (commande.Devise)
            // 4. Le service de conversion traduit le code en DeviseId (table Devises) et cherche dans TauxDeChange
            // 5. Le service retourne le taux le plus récent (ValideDe <= DateActuelle)
            // 6. On calcule : ValeurFCFA = ValeurDevise * TauxDeChange
            if (ligneCommande.ValeurDevise.HasValue && ligneCommande.ValeurDevise.Value > 0)
            {
                try
                {
                    // Utiliser le CODE de la devise de la Commande parente (EUR, USD, XOF, ...)
                    var codeDevise = commande.Devise;
                    
                    // Appeler le service de conversion qui simule l'endpoint du microservice de taux
                    // Le service traduit le code en DeviseId et cherche le taux le plus récent dans TauxDeChange
                    // TODO: Lorsque le microservice de taux sera disponible, remplacer JsonCurrencyConversionService
                    // par HttpCurrencyConversionService qui appellera l'endpoint réel avec le code de la devise
                    var valeurFCFA = await _currencyService.CalculateValeurFCFAAsync(
                        codeDevise, // Code de la devise (ex: EUR, USD)
                        ligneCommande.ValeurDevise.Value // Valeur en devise source
                    );
                    
                    ligneCommande.ValeurFCFA = valeurFCFA;
                    _logger.LogInformation(
                        "ValeurFCFA calculée pour la ligne {LigneId}: {ValeurDevise} {CodeDevise} = {ValeurFCFA} FCFA",
                        ligneCommande.ID,
                        ligneCommande.ValeurDevise.Value,
                        codeDevise,
                        valeurFCFA
                    );
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, 
                        "Erreur lors du calcul de ValeurFCFA pour la devise {CodeDevise}. La ligne sera créée sans ValeurFCFA.",
                        commande.Devise);
                    // Décision : continuer sans ValeurFCFA pour ne pas bloquer la création de la ligne
                    // L'utilisateur pourra corriger manuellement si nécessaire
                    ligneCommande.ValeurFCFA = null;
                }
            }
            
            await _repository.AddLigneCommandeAsync(ligneCommande);
            await _repository.SaveChangesAsync();

            // Les totaux (MasseBrute, MasseNette, ValeurDevise, ValeurFCFA, Volume) 
            // sont calculés automatiquement par le trigger SQL trg_UpdateCommandeTotals

            _logger.LogInformation("Ligne de commande créée avec succès. ID : {LigneId}, NoLigne : {NoLigne}", 
                ligneCommande.ID, ligneCommande.NoLigne);

            return ligneCommande.ID;
        });
    }
} 