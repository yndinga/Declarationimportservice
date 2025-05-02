using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Application.Commands;
using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;

namespace GuotDossierImportation.Application.Services; 
public class CommandeService : ICommandeService
{
    private readonly ICommandeRepository _repository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;

    public CommandeService(
        ICommandeRepository repository, 
        IMapper mapper,
        IMediator mediator)
    {
        _repository = repository;
        _mapper = mapper;
        _mediator = mediator;
    }

    public async Task<IEnumerable<CommandeDetailDto>> GetAllCommandesAsync()
    {
        Console.WriteLine("Récupération de toutes les commandes...");
        var commandes = await _repository.GetAllAsync();
        Console.WriteLine($"Nombre de commandes récupérées : {commandes.Count()}");
        
        var dtos = _mapper.Map<IEnumerable<CommandeDetailDto>>(commandes);
        foreach (var dto in dtos)
        {
            Console.WriteLine($"Commande {dto.ID} - {dto.NoFacture}");
            Console.WriteLine($"- PortEmbarquement : {dto.PortEmbarquement}");
            Console.WriteLine($"- PortDebarquement : {dto.PortDebarquement}");
            Console.WriteLine($"- AeroportEmbarquement : {dto.AeroportEmbarquement}");
            Console.WriteLine($"- AeroportDebarquement : {dto.AeroportDebarquement}");
            Console.WriteLine($"- RouteNationale : {dto.RouteNationale}");
            Console.WriteLine($"- FleuveEmbarquement : {dto.FleuveEmbarquement}");
            Console.WriteLine($"- FleuveDebarquement : {dto.FleuveDebarquement}");
        }
        
        return dtos;
    }

    public async Task<CommandeDetailDto> GetCommandeByIdAsync(Guid id)
    {
        Console.WriteLine($"Récupération de la commande avec l'ID : {id}");
        var commande = await _repository.GetByIdWithDetailsAsync(id);
        if (commande == null)
        {
            throw new NotFoundException($"Commande non trouvée avec l'ID : {id}");
        }

        Console.WriteLine($"Commande trouvée : {commande.NoFacture}");
        var dto = _mapper.Map<CommandeDetailDto>(commande);
        Console.WriteLine("Mapping vers DTO effectué");
        Console.WriteLine($"DTO - PortEmbarquement : {dto.PortEmbarquement}");
        Console.WriteLine($"DTO - PortDebarquement : {dto.PortDebarquement}");
        Console.WriteLine($"DTO - AeroportEmbarquement : {dto.AeroportEmbarquement}");
        Console.WriteLine($"DTO - AeroportDebarquement : {dto.AeroportDebarquement}");
        Console.WriteLine($"DTO - RouteNationale : {dto.RouteNationale}");
        Console.WriteLine($"DTO - FleuveEmbarquement : {dto.FleuveEmbarquement}");
        Console.WriteLine($"DTO - FleuveDebarquement : {dto.FleuveDebarquement}");
        
        return dto;
    }

    public async Task<CommandeDetailDto> CreateCommandeAsync(CreateCommandeDto commandeDto)
    {
        Console.WriteLine("Début de la création de la commande dans le service...");
        var command = _mapper.Map<CreateCommandeCommand>(commandeDto);
        Console.WriteLine("Mapping du DTO vers la commande effectué");

        var commandeId = await _mediator.Send(command);
        Console.WriteLine($"Commande créée avec l'ID : {commandeId}");

        var createdCommande = await _repository.GetByIdWithDetailsAsync(commandeId);
        Console.WriteLine("Récupération des détails de la commande créée");

        return _mapper.Map<CommandeDetailDto>(createdCommande);
    }

    public async Task<CommandeDetailDto> UpdateCommandeAsync(CommandeDetailDto commandeDto)
    {
        var commande = _mapper.Map<Commande>(commandeDto);
        await _repository.UpdateAsync(commande);
        return commandeDto;
    }

    public async Task DeleteCommandeAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<CommandeDetailDto> GetCommandeByDossierAsync(Guid dossierId)
    {
        var commande = await _repository.GetByDossierAsync(dossierId);
        return _mapper.Map<CommandeDetailDto>(commande);
    }

    public async Task<CommandeDetailDto> GetByNoCommandeAsync(string noCommande)
    {
        var commande = await _repository.GetByNoCommandeAsync(noCommande);
        if (commande == null)
        {
            throw new NotFoundException($"Commande non trouvée avec le numéro : {noCommande}");
        }
        return _mapper.Map<CommandeDetailDto>(commande);
    }

    public async Task<LignesCommandeDto> GetLigneCommandeByIdAsync(Guid id)
    {
        var ligneCommande = await _repository.GetLigneCommandeByIdAsync(id);
        return _mapper.Map<LignesCommandeDto>(ligneCommande);
    }

    public async Task<LignesCommandeDto> CreateLigneCommandeAsync(CreateLignesCommandeDto ligneCommandeDto)
    {
        var ligneCommande = _mapper.Map<LignesCommande>(ligneCommandeDto);
        await _repository.AddLigneCommandeAsync(ligneCommande);
        return _mapper.Map<LignesCommandeDto>(ligneCommande);
    }

    public async Task<LignesCommandeDto> UpdateLigneCommandeAsync(LignesCommandeDto ligneCommandeDto)
    {
        var ligneCommande = _mapper.Map<LignesCommande>(ligneCommandeDto);
        await _repository.UpdateLigneCommandeAsync(ligneCommande);
        return ligneCommandeDto;
    }

    public async Task DeleteLigneCommandeAsync(Guid id)
    {
        await _repository.DeleteLigneCommandeAsync(id);
    }
}
