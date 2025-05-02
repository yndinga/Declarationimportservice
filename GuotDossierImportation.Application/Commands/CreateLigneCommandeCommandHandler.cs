namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Linq;

public class CreateLignesCommandeCommandHandler : ICommandHandler<CreateLignesCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateLignesCommandeCommandHandler> _logger;

    public CreateLignesCommandeCommandHandler(
        ICommandeRepository repository,
        IMapper mapper,
        ILogger<CreateLignesCommandeCommandHandler> logger)
    {
        _repository = repository;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<Guid> Handle(CreateLignesCommandeCommand command, CancellationToken cancellationToken)
    {
        using var transaction = await _repository.BeginTransactionAsync();
        try
        {
            _logger.LogInformation("Début de la création de la ligne de commande pour la commande {CommandeId}", command.CommandeId);

            var commande = await _repository.GetByIdWithDetailsAsync(command.CommandeId);
            if (commande == null)
            {
                _logger.LogError("Commande non trouvée avec l'ID {CommandeId}", command.CommandeId);
                throw new NotFoundException("Commande", command.CommandeId);
            }

            // Compter le nombre de lignes existantes pour cette commande
            var nombreLignesExistantes = commande.LignesCommandes.Count;
            _logger.LogInformation("Nombre de lignes existantes pour la commande {CommandeId} : {Count}", command.CommandeId, nombreLignesExistantes);

            // Le NoLigne sera le nombre de lignes existantes + 1
            var nextNoLigne = nombreLignesExistantes + 1;
            _logger.LogInformation("Nouveau numéro de ligne : {NoLigne}", nextNoLigne);

            var ligneCommande = _mapper.Map<LignesCommande>(command);
            ligneCommande.NoLigne = nextNoLigne;
            
            await _repository.AddLigneCommandeAsync(ligneCommande);
            await _repository.SaveChangesAsync();
            await transaction.CommitAsync();

            _logger.LogInformation("Ligne de commande créée avec succès. ID : {LigneId}, NoLigne : {NoLigne}", 
                ligneCommande.ID, ligneCommande.NoLigne);

            return ligneCommande.ID;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la création de la ligne de commande");
            await transaction.RollbackAsync();
            throw;
        }
    }
} 