namespace DeclarationImportationService.Application.Services; 
using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Enums;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Utilities;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using MediatR;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Application.Queries;

public class DossierService : IDossierService
{
    private readonly DossierNumberGenerator _numberGenerator;
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;
    private static readonly Regex _validNoDossierPattern = new Regex(@"^DI-\d{6}-[A-Z]{2}$", RegexOptions.Compiled);
    private readonly ILogger<DossierService> _logger;
    private readonly IMediator _mediator;

    public DossierService(IDossierRepository repository, IMapper mapper, DossierNumberGenerator numberGenerator, ILogger<DossierService> logger, IMediator mediator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
    }

    private void ValidateDossierData(DossierDto dossier)
    {
        if (dossier == null)
            throw new ArgumentNullException(nameof(dossier));

        if (dossier.ID == Guid.Empty)
            throw new ArgumentException("ID de dossier invalide");

        if (!string.IsNullOrEmpty(dossier.NoDossier) && !_validNoDossierPattern.IsMatch(dossier.NoDossier))
            throw new ArgumentException("Format de numéro de dossier invalide");

        if (dossier.Etat < 0 || dossier.Etat > 100)
            throw new ArgumentException("État de dossier invalide");
    }

    private void ValidateCreateDossierData(CreateDossierDto dossier)
    {
        if (dossier == null)
            throw new ArgumentNullException(nameof(dossier));

        if (dossier.Transitaire == Guid.Empty)
            throw new ArgumentException("Transitaire invalide");

        // Vérification des champs Importateur
        if (string.IsNullOrWhiteSpace(dossier.ImportateurNom))
            throw new ArgumentException("ImportateurNom est requis");
        if (string.IsNullOrWhiteSpace(dossier.ImportateurAdresse))
            throw new ArgumentException("ImportateurAdresse est requis");
        if (string.IsNullOrWhiteSpace(dossier.ImportateurPays))
            throw new ArgumentException("ImportateurPays est requis");
        // ... ajouter d'autres vérifications si besoin

        // Vérification des champs Exportateur
        if (string.IsNullOrWhiteSpace(dossier.ExportateurNom))
            throw new ArgumentException("ExportateurNom est requis");
        if (string.IsNullOrWhiteSpace(dossier.ExportateurAdresse))
            throw new ArgumentException("ExportateurAdresse est requis");
        if (string.IsNullOrWhiteSpace(dossier.ExportateurPays))
            throw new ArgumentException("ExportateurPays est requis");
        // ... ajouter d'autres vérifications si besoin

        if (string.IsNullOrWhiteSpace(dossier.Departement))
            throw new ArgumentException("Département invalide");

        if (string.IsNullOrWhiteSpace(dossier.Module))
            throw new ArgumentException("Module invalide");
    }

    public async Task<DossierDto> GetDossierByIdAsync(Guid id)
    {
        var dossier = await _repository.GetByIdAsync(id, true);
        if (dossier == null)
            throw new KeyNotFoundException($"Dossier non trouvé avec l'ID : {id}");
        var dossierDto = _mapper.Map<DossierDto>(dossier);
        MapTransportsToCommandes(dossier, dossierDto);
        return dossierDto;
    }

    public async Task<DossierDto> GetDossierByNumeroAsync(string noDossier)
    {
        var dossier = await _repository.GetByNoAsync(noDossier, true);
        var dossierDto = _mapper.Map<DossierDto>(dossier);
        MapTransportsToCommandes(dossier, dossierDto);
        return dossierDto;
    }

    private void MapTransportsToCommandes(Dossier dossier, DossierDto dossierDto)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(dossierDto);
        // Mapper manuellement les transports pour chaque commande
        if (dossierDto.Commandes != null && dossier.Commandes != null)
        {
            foreach (var commandeDto in dossierDto.Commandes)
            {
                var commandeEntity = dossier.Commandes.FirstOrDefault(c => c.ID == commandeDto.ID);
                if (commandeEntity != null)
                {
                    if (commandeEntity.Maritime != null)
                    {
                        commandeDto.PortEmbarquement = commandeEntity.Maritime.PortEmbarquement;
                        commandeDto.PortDebarquement = commandeEntity.Maritime.PortDebarquement;
                    }
                    if (commandeEntity.Aerien != null)
                    {
                        commandeDto.AeroportEmbarquement = commandeEntity.Aerien.AeroportEmbarquement;
                        commandeDto.AeroportDebarquement = commandeEntity.Aerien.AeroportDebarquement;
                    }
                    if (commandeEntity.Routier != null)
                    {
                        commandeDto.RouteNationale = commandeEntity.Routier.RouteNationale;
                    }
                    if (commandeEntity.Fluvial != null)
                    {
                        commandeDto.FleuveEmbarquement = commandeEntity.Fluvial.FleuveEmbarquement;
                        commandeDto.FleuveDebarquement = commandeEntity.Fluvial.FleuveDebarquement;
                    }
                }
            }
        }
    }

    public async Task<IEnumerable<DossierDto>> GetAllDossiersAsync()
    {
        var dossiers = await _repository.GetAllAsync(false);
        return _mapper.Map<IEnumerable<DossierDto>>(dossiers);
    }

    public async Task<DossierDto> CreateDossierAsync(CreateDossierDto createDossierDto)
    {
        _logger.LogInformation("Début de la création du dossier");
        
        var command = _mapper.Map<CreateDossierCommand>(createDossierDto);
        var dossierId = await _mediator.Send(command);
        _logger.LogInformation("Dossier créé avec l'ID: {DossierId}", dossierId);
        
        var query = new GetDossierByIdQuery((Guid)dossierId);
        var dossier = (DossierDto)await _mediator.Send(query);
        _logger.LogInformation("Dossier récupéré avec succès");
        
        return dossier;
    }

    public async Task<DossierDto> UpdateDossierAsync(DossierDto dossierDto)
    {
        ValidateDossierData(dossierDto);
        var dossier = _mapper.Map<Dossier>(dossierDto);
        await _repository.UpdateAsync(dossier);
        return _mapper.Map<DossierDto>(dossier);
    }

    public async Task DeleteDossierAsync(Guid id)
    {
        await _repository.DeleteAsync(id);
    }

    public async Task<Dossier> GetLastDossierAsync()
    {
        return await _repository.GetLastDossierAsync();
    }

    public async Task<string> GenerateDossierNumberAsync(Guid dossierId)
    {
        try
        {
            var dossier = await _repository.GetByIdAsync(dossierId);
            if (dossier == null)
                throw new Exception("Dossier non trouvé");

            if (!string.IsNullOrEmpty(dossier.NoDossier))
            {
                dossier.Etat = 79;
                await _repository.UpdateAsync(dossier);
                return dossier.NoDossier;
            }

            return await _numberGenerator.GenerateDossierNumberAndUpdateStatusAsync(dossier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la génération du numéro de dossier pour l'ID: {DossierId}", dossierId);
            throw;
        }
    }
}
