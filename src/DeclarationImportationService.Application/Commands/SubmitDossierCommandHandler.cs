namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Utilities;
using Microsoft.Extensions.Logging;
using MediatR;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

public class SubmitDossierCommandHandler : ICommandHandler<SubmitDossierCommand, string>, IRequestHandler<SubmitDossierCommand, string>
{
    private readonly IDossierRepository _repository;
    private readonly DossierNumberGenerator _numberGenerator;
    private readonly ILogger<SubmitDossierCommandHandler> _logger;

    public SubmitDossierCommandHandler(
        IDossierRepository repository,
        DossierNumberGenerator numberGenerator,
        ILogger<SubmitDossierCommandHandler> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string> Handle(SubmitDossierCommand command, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Début de la soumission du dossier {DossierId}", command.DossierId);

            // Récupérer le dossier avec ses relations (Commandes et LignesCommandes)
            var dossier = await _repository.GetByIdAsync(command.DossierId, includeDetails: true);
            if (dossier == null)
            {
                _logger.LogWarning("Dossier non trouvé: {DossierId}", command.DossierId);
                throw new Exception("Dossier non trouvé");
            }

            // Validation: Le dossier doit avoir au moins une commande
            if (dossier.Commandes == null || !dossier.Commandes.Any())
            {
                _logger.LogWarning("Le dossier {DossierId} n'a aucune commande", command.DossierId);
                throw new InvalidOperationException("Le dossier doit avoir au moins une commande pour être soumis");
            }

            // Validation: Chaque commande doit avoir au moins une ligne de commande
            var commandesSansLignes = dossier.Commandes.Where(c => c.LignesCommandes == null || !c.LignesCommandes.Any()).ToList();
            if (commandesSansLignes.Any())
            {
                _logger.LogWarning("Le dossier {DossierId} contient des commandes sans lignes de commande", command.DossierId);
                throw new InvalidOperationException("Toutes les commandes doivent avoir au moins une ligne de commande pour soumettre le dossier");
            }

            // Si le dossier a déjà un numéro, on met à jour l'état à 79 (soumis)
            if (!string.IsNullOrEmpty(dossier.NoDossier))
            {
                _logger.LogInformation("Le dossier {DossierId} a déjà un numéro: {NoDossier}", command.DossierId, dossier.NoDossier);
                dossier.Etat = 79;
                await _repository.UpdateAsync(dossier);
                return dossier.NoDossier;
            }

            // Génération du numéro de dossier et mise à jour du statut
            var numeroDossier = await _numberGenerator.GenerateDossierNumberAndUpdateStatusAsync(dossier);
            
            _logger.LogInformation("Dossier {DossierId} soumis avec succès. Numéro: {NoDossier}", command.DossierId, numeroDossier);
            
            return numeroDossier;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la soumission du dossier {DossierId}", command.DossierId);
            throw;
        }
    }
}

