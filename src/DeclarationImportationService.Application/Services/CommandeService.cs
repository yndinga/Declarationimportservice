using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Threading;
using MediatR;
using System.Linq;

namespace DeclarationImportationService.Application.Services; 
public class CommandeService : ICommandeService
{
    private readonly ICommandeRepository _repository;
    private readonly IMapper _mapper;
    private readonly IMediator _mediator;
    private readonly ICommandeCurrencyCalculationService _currencyCalculationService;

    public CommandeService(
        ICommandeRepository repository, 
        IMapper mapper,
        IMediator mediator,
        ICommandeCurrencyCalculationService currencyCalculationService)
    {
        _repository = repository;
        _mapper = mapper;
        _mediator = mediator;
        _currencyCalculationService = currencyCalculationService;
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
        
        // Vérifier si les relations sont chargées
        Console.WriteLine($"=== ENTITÉS CHARGÉES DEPUIS LA BASE ===");
        Console.WriteLine($"Maritime est null ? {commande.Maritime == null}");
        if (commande.Maritime != null)
        {
            Console.WriteLine($"  Maritime - PortEmbarquement: {commande.Maritime.PortEmbarquement}");
            Console.WriteLine($"  Maritime - PortDebarquement: {commande.Maritime.PortDebarquement}");
        }
        Console.WriteLine($"Aerien est null ? {commande.Aerien == null}");
        if (commande.Aerien != null)
        {
            Console.WriteLine($"  Aerien - AeroportEmbarquement: {commande.Aerien.AeroportEmbarquement}");
            Console.WriteLine($"  Aerien - AeroportDebarquement: {commande.Aerien.AeroportDebarquement}");
        }
        Console.WriteLine($"Routier est null ? {commande.Routier == null}");
        if (commande.Routier != null)
        {
            Console.WriteLine($"  Routier - RouteNationale: {commande.Routier.RouteNationale}");
        }
        Console.WriteLine($"Fluvial est null ? {commande.Fluvial == null}");
        if (commande.Fluvial != null)
        {
            Console.WriteLine($"  Fluvial - FleuveEmbarquement: {commande.Fluvial.FleuveEmbarquement}");
            Console.WriteLine($"  Fluvial - FleuveDebarquement: {commande.Fluvial.FleuveDebarquement}");
        }

        // Les totaux sont déjà calculés par le trigger SQL dans la base de données
        // Pas besoin de les recalculer ici
        
        var dto = _mapper.Map<CommandeDetailDto>(commande);
        Console.WriteLine("=== MAPPING AUTOMAPPER TERMINÉ ===");
        
        // Mapper manuellement les transports (workaround pour AutoMapper)
        Console.WriteLine("=== MAPPING MANUEL DES TRANSPORTS ===");
        if (commande.Maritime != null)
        {
            Console.WriteLine($"Mapping Maritime: {commande.Maritime.PortEmbarquement} -> {commande.Maritime.PortDebarquement}");
            dto.PortEmbarquement = commande.Maritime.PortEmbarquement;
            dto.PortDebarquement = commande.Maritime.PortDebarquement;
        }
        if (commande.Aerien != null)
        {
            Console.WriteLine($"Mapping Aerien: {commande.Aerien.AeroportEmbarquement} -> {commande.Aerien.AeroportDebarquement}");
            dto.AeroportEmbarquement = commande.Aerien.AeroportEmbarquement;
            dto.AeroportDebarquement = commande.Aerien.AeroportDebarquement;
        }
        if (commande.Routier != null)
        {
            Console.WriteLine($"Mapping Routier: {commande.Routier.RouteNationale}");
            dto.RouteNationale = commande.Routier.RouteNationale;
        }
        if (commande.Fluvial != null)
        {
            Console.WriteLine($"Mapping Fluvial: {commande.Fluvial.FleuveEmbarquement} -> {commande.Fluvial.FleuveDebarquement}");
            dto.FleuveEmbarquement = commande.Fluvial.FleuveEmbarquement;
            dto.FleuveDebarquement = commande.Fluvial.FleuveDebarquement;
        }
        
        Console.WriteLine("=== RÉSULTAT FINAL ===");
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
        var commande = await _repository.GetByIdAsync(commandeDto.ID);
        if (commande == null)
        {
            throw new NotFoundException($"Commande non trouvée avec l'ID : {commandeDto.ID}");
        }

        // Le PUT remplace les transports : un groupe vide retire le transport existant.
        static string? Normalize(string? value)
        {
            var text = value?.Trim();
            return string.IsNullOrWhiteSpace(text) || string.Equals(text, "string", StringComparison.OrdinalIgnoreCase)
                ? null : text;
        }
        static void ValidatePair(string? start, string? end, string label)
        {
            if ((start == null) != (end == null))
                throw new ValidationException($"Transport {label} incomplet : les lieux de depart et d'arrivee doivent etre renseignes ensemble.");
        }

        var portEmb = Normalize(commandeDto.PortEmbarquement);
        var portDeb = Normalize(commandeDto.PortDebarquement);
        var aerEmb = Normalize(commandeDto.AeroportEmbarquement);
        var aerDeb = Normalize(commandeDto.AeroportDebarquement);
        var fluvEmb = Normalize(commandeDto.FleuveEmbarquement);
        var fluvDeb = Normalize(commandeDto.FleuveDebarquement);
        var route = Normalize(commandeDto.RouteNationale);
        ValidatePair(portEmb, portDeb, "maritime");
        ValidatePair(aerEmb, aerDeb, "aerien");
        ValidatePair(fluvEmb, fluvDeb, "fluvial");

        _mapper.Map(commandeDto, commande);
        await _currencyCalculationService.ApplyAsync(commande);

        if (portEmb == null) commande.Maritime = null;
        else
        {
            commande.Maritime ??= new Maritime { CommandeId = commande.ID };
            commande.Maritime.PortEmbarquement = portEmb;
            commande.Maritime.PortDebarquement = portDeb!;
        }
        if (aerEmb == null) commande.Aerien = null;
        else
        {
            commande.Aerien ??= new Aerien { CommandeId = commande.ID };
            commande.Aerien.AeroportEmbarquement = aerEmb;
            commande.Aerien.AeroportDebarquement = aerDeb!;
        }
        if (fluvEmb == null) commande.Fluvial = null;
        else
        {
            commande.Fluvial ??= new Fluvial { CommandeId = commande.ID };
            commande.Fluvial.FleuveEmbarquement = fluvEmb;
            commande.Fluvial.FleuveDebarquement = fluvDeb!;
        }
        if (route == null) commande.Routier = null;
        else
        {
            commande.Routier ??= new Routier { CommandeId = commande.ID };
            commande.Routier.RouteNationale = route;
        }
        await _repository.SaveChangesAsync();
        return _mapper.Map<CommandeDetailDto>(commande);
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
}
