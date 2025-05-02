namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using AutoMapper;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Threading;
using System.Threading.Tasks;

public class CreateCommandeCommandHandler : ICommandHandler<CreateCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IMapper _mapper;

    public CreateCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IMapper mapper)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateCommandeCommand command, CancellationToken cancellationToken)
    {
        Console.WriteLine("Début du traitement de la commande...");
        Console.WriteLine($"DossierId: {command.DossierId}");
        Console.WriteLine($"NoFacture: {command.NoFacture}");
        Console.WriteLine($"Intitule: {command.Intitule}");

        if (command == null)
            throw new ArgumentNullException(nameof(command), "La commande ne peut pas être null");

        if (string.IsNullOrWhiteSpace(command.NoFacture))
            throw new ValidationException("Le numéro de facture est obligatoire");

        if (string.IsNullOrWhiteSpace(command.Intitule))
            throw new ValidationException("L'intitulé est obligatoire");

        using var transaction = await _repository.BeginTransactionAsync();
        try
        {
            Console.WriteLine("Début de la création de la commande...");
            var dossier = await _dossierRepository.GetByIdAsync(command.DossierId);
            if (dossier == null)
            {
                Console.WriteLine($"Dossier non trouvé avec l'ID : {command.DossierId}");
                throw new NotFoundException($"Le dossier avec l'ID {command.DossierId} n'a pas été trouvé", command.DossierId);
            }

            Console.WriteLine($"Dossier trouvé avec l'ID : {dossier.ID}");

            var commande = _mapper.Map<Commande>(command);
            if (commande == null)
                throw new MappingException("Erreur lors du mapping de la commande");

            Console.WriteLine("Mapping de la commande effectué");

            var result = await _repository.AddAsync(commande);
            if (result == null)
                throw new DatabaseException("Erreur lors de l'ajout de la commande dans la base de données");

            Console.WriteLine($"Commande créée avec l'ID : {result.ID}");

            try
            {
                if (command.PortEmbarquement.HasValue && command.PortDebarquement.HasValue)
                {
                    Console.WriteLine($"Ajout des ports : Embarquement={command.PortEmbarquement}, Débarquement={command.PortDebarquement}");
                    var maritime = new Maritime 
                    { 
                        CommandeId = result.ID,
                        PortEmbarquement = command.PortEmbarquement.Value,
                        PortDebarquement = command.PortDebarquement.Value,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    };
                    await _repository.AddMaritimeAsync(maritime);
                    Console.WriteLine("Transport maritime ajouté");
                }

                if (command.AeroportEmbarquement.HasValue && command.AeroportDebarquement.HasValue)
                {
                    Console.WriteLine($"Ajout des aéroports : Embarquement={command.AeroportEmbarquement}, Débarquement={command.AeroportDebarquement}");
                    var aerien = new Aerien 
                    { 
                        CommandeId = result.ID,
                        AeroportEmbarquement = command.AeroportEmbarquement.Value,
                        AeroportDebarquement = command.AeroportDebarquement.Value,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    };
                    await _repository.AddAerienAsync(aerien);
                    Console.WriteLine("Transport aérien ajouté");
                }

                if (command.RouteNationale.HasValue)
                {
                    Console.WriteLine($"Ajout de la route nationale : {command.RouteNationale}");
                    var routier = new Routier 
                    { 
                        CommandeId = result.ID,
                        RouteNationale = command.RouteNationale.Value,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    };
                    await _repository.AddRoutierAsync(routier);
                    Console.WriteLine("Transport routier ajouté");
                }

                if (command.FleuveEmbarquement.HasValue && command.FleuveDebarquement.HasValue)
                {
                    Console.WriteLine($"Ajout des fleuves : Embarquement={command.FleuveEmbarquement}, Débarquement={command.FleuveDebarquement}");
                    var fluvial = new Fluvial 
                    { 
                        CommandeId = result.ID,
                        FleuveEmbarquement = command.FleuveEmbarquement.Value,
                        FleuveDebarquement = command.FleuveDebarquement.Value,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    };
                    await _repository.AddFluvialAsync(fluvial);
                    Console.WriteLine("Transport fluvial ajouté");
                }
            }
            catch (Exception ex)
            {
                throw new TransportException("Erreur lors de l'ajout des informations de transport", ex);
            }

            try
            {
                await _repository.SaveChangesAsync();
                Console.WriteLine("Sauvegarde des modifications...");
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Erreur lors de la sauvegarde des modifications", ex);
            }

            try
            {
                Console.WriteLine("Commit de la transaction...");
                await transaction.CommitAsync();
                Console.WriteLine("Transaction validée avec succès");
            }
            catch (Exception ex)
            {
                throw new TransactionException("Erreur lors de la validation de la transaction", ex);
            }

            // Vérification après sauvegarde
            var commandeVerifiee = await _repository.GetByIdWithDetailsAsync(result.ID);
            if (commandeVerifiee == null)
                throw new VerificationException($"La commande créée avec l'ID {result.ID} n'a pas été trouvée lors de la vérification");

            Console.WriteLine($"Vérification après sauvegarde - Commande ID: {commandeVerifiee.ID}");
            
            if (commandeVerifiee.Maritime != null)
                Console.WriteLine($"Transport maritime ajouté - Ports: {commandeVerifiee.Maritime.PortEmbarquement} -> {commandeVerifiee.Maritime.PortDebarquement}");
            
            if (commandeVerifiee.Aerien != null)
                Console.WriteLine($"Transport aérien ajouté - Aéroports: {commandeVerifiee.Aerien.AeroportEmbarquement} -> {commandeVerifiee.Aerien.AeroportDebarquement}");
            
            if (commandeVerifiee.Routier != null)
                Console.WriteLine($"Transport routier ajouté - Route: {commandeVerifiee.Routier.RouteNationale}");
            
            if (commandeVerifiee.Fluvial != null)
                Console.WriteLine($"Transport fluvial ajouté - Fleuves: {commandeVerifiee.Fluvial.FleuveEmbarquement} -> {commandeVerifiee.Fluvial.FleuveDebarquement}");

            return result.ID;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Erreur lors de la création de la commande : {ex.Message}");
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Détails de l'erreur : {ex.InnerException.Message}");
            }
            try
            {
                await transaction.RollbackAsync();
                Console.WriteLine("Transaction annulée avec succès");
            }
            catch (Exception rollbackEx)
            {
                Console.WriteLine($"Erreur lors de l'annulation de la transaction : {rollbackEx.Message}");
                throw new TransactionException("Erreur lors de l'annulation de la transaction", rollbackEx);
            }
            throw;
        }
    }
} 