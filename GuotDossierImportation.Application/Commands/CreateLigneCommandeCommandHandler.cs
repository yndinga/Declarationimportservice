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
            var commande = await _repository.GetByIdWithDetailsAsync(command.CommandeId);
            if (commande == null)
                throw new NotFoundException("Commande", command.CommandeId);

            // Calculer le prochain numéro de ligne
            var nextNoLigne = commande.LignesCommandes.Any() 
                ? commande.LignesCommandes.Max(l => l.NoLigne) + 1 
                : 1;

            var ligneCommande = _mapper.Map<LignesCommande>(command);
            ligneCommande.NoLigne = nextNoLigne;
            
            await _repository.AddLigneCommandeAsync(ligneCommande);
            await _repository.SaveChangesAsync();

            return ligneCommande.ID;
        }
        catch
        {
            await _repository.SaveChangesAsync();
            throw;
        }
    }
} 