namespace GuotDossierImportation.Application.Services; 
using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Models;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Utilities;
using System.Text.RegularExpressions;
using Microsoft.Extensions.Logging;
using MediatR;
using GuotDossierImportation.Application.Commands;
using GuotDossierImportation.Application.Queries;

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

        if (dossier.Importateur == Guid.Empty)
            throw new ArgumentException("Importateur invalide");

        if (dossier.Exportateur == Guid.Empty)
            throw new ArgumentException("Exportateur invalide");

        if (dossier.Departement == Guid.Empty)
            throw new ArgumentException("Département invalide");

        if (dossier.Module == Guid.Empty)
            throw new ArgumentException("Module invalide");
    }

    public async Task<DossierDto> GetDossierByIdAsync(Guid id)
    {
        var dossier = await _repository.GetByIdAsync(id, true);
        return _mapper.Map<DossierDto>(dossier);
    }

    public async Task<DossierDto> GetDossierByNumeroAsync(string noDossier)
    {
        var dossier = await _repository.GetByNoAsync(noDossier, true);
        return _mapper.Map<DossierDto>(dossier);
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
        command.Etat = 42; // Définir automatiquement l'état à 42
        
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
            Console.WriteLine($"Erreur lors de la génération du numéro de dossier : {ex.Message}");
            if (ex.InnerException != null)
                Console.WriteLine($"Détails : {ex.InnerException.Message}");
            throw;
        }
    }
}
