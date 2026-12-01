namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Constants;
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
    private readonly ICommandeRepository _commandeRepository;
    private readonly IDocumentRepository _documentRepository;
    private readonly DossierNumberGenerator _numberGenerator;
    private readonly IVisaDossierSagaService _visaDossierSagaService;
    private readonly ILogger<SubmitDossierCommandHandler> _logger;

    public SubmitDossierCommandHandler(
        IDossierRepository repository,
        ICommandeRepository commandeRepository,
        IDocumentRepository documentRepository,
        DossierNumberGenerator numberGenerator,
        IVisaDossierSagaService visaDossierSagaService,
        ILogger<SubmitDossierCommandHandler> logger)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _commandeRepository = commandeRepository ?? throw new ArgumentNullException(nameof(commandeRepository));
        _documentRepository = documentRepository ?? throw new ArgumentNullException(nameof(documentRepository));
        _numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        _visaDossierSagaService = visaDossierSagaService ?? throw new ArgumentNullException(nameof(visaDossierSagaService));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task<string> Handle(SubmitDossierCommand command, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation("Debut de la soumission du dossier {DossierId}", command.DossierId);

            var dossier = await _repository.GetByIdAsync(command.DossierId, includeDetails: true);
            if (dossier == null)
            {
                _logger.LogWarning("Dossier non trouve: {DossierId}", command.DossierId);
                throw new Exception("Dossier non trouve");
            }

            if (dossier.Etat == DossierEtatCodes.RefuseLegacy || dossier.Etat == DossierEtatCodes.RefuseSecondaireLegacy)
            {
                throw new InvalidOperationException("Un dossier refuse est terminal et ne peut pas etre soumis a nouveau.");
            }

            if (dossier.Etat == DossierEtatCodes.SoumisLegacy || dossier.Etat == DossierEtatCodes.ModificationSoumiseLegacy || dossier.Etat == DossierEtatCodes.EnCoursAmendementLegacy)
            {
                _logger.LogWarning("Dossier {DossierId} deja dans le circuit de signature (etat {Etat})", command.DossierId, dossier.Etat);
                throw new InvalidOperationException("Ce dossier est deja dans le circuit de signature et ne peut pas etre soumis a nouveau.");
            }

            if (dossier.Commandes == null || !dossier.Commandes.Any())
            {
                _logger.LogWarning("Le dossier {DossierId} n'a aucune commande", command.DossierId);
                throw new InvalidOperationException("Le dossier doit avoir au moins une commande pour etre soumis");
            }

            var commandesSansLignes = dossier.Commandes.Where(c => c.LignesCommandes == null || !c.LignesCommandes.Any()).ToList();
            if (commandesSansLignes.Any())
            {
                _logger.LogWarning("Le dossier {DossierId} contient des commandes sans lignes de commande", command.DossierId);
                throw new InvalidOperationException("Toutes les commandes doivent avoir au moins une ligne de commande pour soumettre le dossier");
            }

            var hasDocument = await _documentRepository.ExistsByDossierIdAsync(command.DossierId, cancellationToken);
            if (!hasDocument)
            {
                _logger.LogWarning("Le dossier {DossierId} n'a aucun document attache", command.DossierId);
                throw new InvalidOperationException("Le dossier doit avoir au moins un document attache pour etre soumis");
            }

            await _commandeRepository.ApplySubmissionCalculationsAsync(command.DossierId);

            string numeroDossier;
            if (dossier.Etat == DossierEtatCodes.ModificationDemandeeLegacy)
            {
                if (string.IsNullOrWhiteSpace(dossier.NoDossier))
                {
                    throw new InvalidOperationException("Un dossier en modification demandee doit deja avoir un numero de dossier.");
                }

                dossier.Etat = DossierEtatCodes.ModificationSoumiseLegacy;
                await _repository.UpdateAsync(dossier);
                numeroDossier = dossier.NoDossier;
            }
            else
            {
                if (!string.IsNullOrEmpty(dossier.NoDossier))
                {
                    _logger.LogWarning("Dossier {DossierId} deja soumis avec numero: {NoDossier}", command.DossierId, dossier.NoDossier);
                    throw new InvalidOperationException($"Ce dossier est deja soumis (numero {dossier.NoDossier}) et ne peut plus etre soumis.");
                }

                numeroDossier = await _numberGenerator.GenerateDossierNumberAndUpdateStatusAsync(dossier);
            }

            await _visaDossierSagaService.RouteDossierVersVisasAsync(dossier, cancellationToken);

            _logger.LogInformation("Dossier {DossierId} soumis avec succes. Numero: {NoDossier} Etat={Etat}", command.DossierId, numeroDossier, dossier.Etat);

            return numeroDossier;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la soumission du dossier {DossierId}", command.DossierId);
            throw;
        }
    }
}


