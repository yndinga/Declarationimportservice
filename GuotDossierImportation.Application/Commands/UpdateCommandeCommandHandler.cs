namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using AutoMapper;
using System;
using System.Threading;
using System.Threading.Tasks;

public class UpdateCommandeCommandHandler : ICommandHandler<UpdateCommandeCommand, bool>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IMapper _mapper;

    public UpdateCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IMapper mapper)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateCommandeCommand command, CancellationToken cancellationToken)
    {
        using var transaction = await _repository.BeginTransactionAsync();
        try
        {
            var dossier = await _dossierRepository.GetByIdAsync(command.DossierId);
            if (dossier == null)
                throw new NotFoundException("Dossier", command.DossierId);

            var existingCommande = await _repository.GetByIdWithDetailsAsync(command.Id);
            if (existingCommande == null)
                throw new NotFoundException("Commande", command.Id);

            var commande = _mapper.Map<Commande>(command);
            await _repository.UpdateAsync(commande);

            // Mettre à jour le transport approprié selon le module du dossier
            switch (dossier.Module.ToString())
            {
                case "MARITIME":
                    if (command.PortEmbarquement == null || command.PortDebarquement == null)
                        throw new ValidationException("Les ports d'embarquement et de débarquement sont requis pour un transport maritime");
                    
                    if (existingCommande.Maritime != null)
                    {
                        existingCommande.Maritime.PortEmbarquement = command.PortEmbarquement.Value;
                        existingCommande.Maritime.PortDebarquement = command.PortDebarquement.Value;
                        await _repository.UpdateMaritimeAsync(existingCommande.Maritime);
                    }
                    else
                    {
                        await _repository.AddMaritimeAsync(new Maritime 
                        { 
                            CommandeId = command.Id,
                            PortEmbarquement = command.PortEmbarquement.Value,
                            PortDebarquement = command.PortDebarquement.Value
                        });
                    }
                    break;

                case "AERIEN":
                    if (command.AeroportEmbarquement == null || command.AeroportDebarquement == null)
                        throw new ValidationException("Les aéroports d'embarquement et de débarquement sont requis pour un transport aérien");
                    
                    if (existingCommande.Aerien != null)
                    {
                        existingCommande.Aerien.AeroportEmbarquement = command.AeroportEmbarquement.Value;
                        existingCommande.Aerien.AeroportDebarquement = command.AeroportDebarquement.Value;
                        await _repository.UpdateAerienAsync(existingCommande.Aerien);
                    }
                    else
                    {
                        await _repository.AddAerienAsync(new Aerien 
                        { 
                            CommandeId = command.Id,
                            AeroportEmbarquement = command.AeroportEmbarquement.Value,
                            AeroportDebarquement = command.AeroportDebarquement.Value
                        });
                    }
                    break;

                case "ROUTIER":
                    if (command.RouteNationale == null)
                        throw new ValidationException("La route nationale est requise pour un transport routier");
                    
                    if (existingCommande.Routier != null)
                    {
                        existingCommande.Routier.RouteNationale = command.RouteNationale.Value;
                        await _repository.UpdateRoutierAsync(existingCommande.Routier);
                    }
                    else
                    {
                        await _repository.AddRoutierAsync(new Routier 
                        { 
                            CommandeId = command.Id,
                            RouteNationale = command.RouteNationale.Value
                        });
                    }
                    break;

                case "FLUVIAL":
                    if (command.FleuveEmbarquement == null || command.FleuveDebarquement == null)
                        throw new ValidationException("Les fleuves d'embarquement et de débarquement sont requis pour un transport fluvial");
                    
                    if (existingCommande.Fluvial != null)
                    {
                        existingCommande.Fluvial.FleuveEmbarquement = command.FleuveEmbarquement.Value;
                        existingCommande.Fluvial.FleuveDebarquement = command.FleuveDebarquement.Value;
                        await _repository.UpdateFluvialAsync(existingCommande.Fluvial);
                    }
                    else
                    {
                        await _repository.AddFluvialAsync(new Fluvial 
                        { 
                            CommandeId = command.Id,
                            FleuveEmbarquement = command.FleuveEmbarquement.Value,
                            FleuveDebarquement = command.FleuveDebarquement.Value
                        });
                    }
                    break;

                default:
                    throw new ValidationException($"Module de transport non valide: {dossier.Module}");
            }

            await _repository.SaveChangesAsync();
            return true;
        }
        catch
        {
            await _repository.SaveChangesAsync();
            throw;
        }
    }
} 