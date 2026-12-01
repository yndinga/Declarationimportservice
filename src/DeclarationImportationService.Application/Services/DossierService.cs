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
using DeclarationImportationService.Domain.Constants;

public class DossierService : IDossierService
{
    private readonly DossierNumberGenerator _numberGenerator;
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;
    private static readonly Regex _validNoDossierPattern = new Regex(@"^DI-\d{6}-[A-Z]{2}$", RegexOptions.Compiled);
    private readonly ILogger<DossierService> _logger;
    private readonly IMediator _mediator;
    private readonly ICurrentUserService _currentUser;
    private readonly IReferentielValidator _referentielValidator;

    public DossierService(IDossierRepository repository, IMapper mapper, DossierNumberGenerator numberGenerator, ILogger<DossierService> logger, IMediator mediator, ICurrentUserService currentUser, IReferentielValidator referentielValidator)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _numberGenerator = numberGenerator ?? throw new ArgumentNullException(nameof(numberGenerator));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        _currentUser = currentUser ?? throw new ArgumentNullException(nameof(currentUser));
        _referentielValidator = referentielValidator ?? throw new ArgumentNullException(nameof(referentielValidator));
    }

    private void ValidateDossierData(DossierDto dossier)
    {
        if (dossier == null)
            throw new ArgumentNullException(nameof(dossier));

        if (dossier.ID == Guid.Empty)
            throw new ArgumentException("ID de dossier invalide");

        if (!string.IsNullOrEmpty(dossier.NoDossier) && !_validNoDossierPattern.IsMatch(dossier.NoDossier))
            throw new ArgumentException("Format de numÃ©ro de dossier invalide");

        if (dossier.Etat < 0 || dossier.Etat > 100)
            throw new ArgumentException("Ã‰tat de dossier invalide");
    }

    private void ValidateCreateDossierData(CreateDossierDto dossier)
    {
        if (dossier == null)
            throw new ArgumentNullException(nameof(dossier));

        if (string.IsNullOrWhiteSpace(dossier.Transitaire))
            throw new ArgumentException("Transitaire invalide");

        // VÃ©rification des champs Importateur
        if (string.IsNullOrWhiteSpace(dossier.ImportateurNom))
            throw new ArgumentException("ImportateurNom est requis");
        if (string.IsNullOrWhiteSpace(dossier.ImportateurAdresse))
            throw new ArgumentException("ImportateurAdresse est requis");
        if (string.IsNullOrWhiteSpace(dossier.ImportateurPays))
            throw new ArgumentException("ImportateurPays est requis");
        // ... ajouter d'autres vÃ©rifications si besoin

        // VÃ©rification des champs Exportateur
        if (string.IsNullOrWhiteSpace(dossier.ExportateurNom))
            throw new ArgumentException("ExportateurNom est requis");
        if (string.IsNullOrWhiteSpace(dossier.ExportateurAdresse))
            throw new ArgumentException("ExportateurAdresse est requis");
        if (string.IsNullOrWhiteSpace(dossier.ExportateurPays))
            throw new ArgumentException("ExportateurPays est requis");
        // ... ajouter d'autres vÃ©rifications si besoin

        if (string.IsNullOrWhiteSpace(dossier.Departement))
            throw new ArgumentException("DÃ©partement invalide");

        if (string.IsNullOrWhiteSpace(dossier.Regime))
            throw new ArgumentException("Regime invalide");

        var regime = dossier.Regime.Trim().ToUpperInvariant();
        if (regime != "ASI" && regime != "DI")
            throw new ArgumentException("Regime invalide. Valeurs attendues : ASI ou DI.");

        if (string.IsNullOrWhiteSpace(dossier.ModeDeTransport))
            throw new ArgumentException("ModeDeTransport invalide");

    }

    public async Task<DossierDto> GetDossierByIdAsync(Guid id)
    {
        var dossier = await _repository.GetByIdAsync(id, true);
        if (dossier == null)
            throw new KeyNotFoundException($"Dossier non trouvÃ© avec l'ID : {id}");
        if (!CanCurrentUserSeeDossier(dossier))
            throw new KeyNotFoundException($"Dossier non visible avec l'ID : {id}");
        var dossierDto = _mapper.Map<DossierDto>(dossier);
        MapTransportsToCommandes(dossier, dossierDto);
        return dossierDto;
    }

    public async Task<DossierDto> GetDossierByNumeroAsync(string noDossier)
    {
        var dossier = await _repository.GetByNoAsync(noDossier, true);
        if (!CanCurrentUserSeeDossier(dossier))
            throw new KeyNotFoundException($"Dossier non visible avec le numero : {noDossier}");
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
        return _mapper.Map<IEnumerable<DossierDto>>(dossiers.Where(CanCurrentUserSeeDossier));
    }

    private bool CanCurrentUserSeeDossier(Dossier? dossier)
    {
        if (dossier is null)
            return false;

        var organisationCode = NormalizeCode(_currentUser.OrganisationCode);
        if (string.IsNullOrWhiteSpace(organisationCode))
            return false;

        if (IsPrivilegedProfile())
            return true;

        if (CodesEqual(dossier.OCRE, organisationCode))
            return true;

        if (CodesEqual(dossier.Transitaire, organisationCode))
        {
            return dossier.Etat == DossierEtatCodes.SigneLegacy;
        }

        return false;
    }

    private bool IsPrivilegedProfile()
    {
        return MatchesProfile(_currentUser.OrganisationType, "ADMIN", "SYSTEM") ||
               _currentUser.Roles.Any(role => MatchesProfile(role, "ADMIN", "SYSTEM"));
    }

    private bool IsTransitaireProfile()
    {
        return MatchesProfile(_currentUser.OrganisationType, "TRAN", "TRANSITAIRE") ||
               _currentUser.Roles.Any(role => MatchesProfile(role, "TRAN", "TRANSITAIRE"));
    }

    private bool IsImportateurProfile()
    {
        return MatchesProfile(_currentUser.OrganisationType, "IMEX", "IMPORTATEUR") ||
               _currentUser.Roles.Any(role => MatchesProfile(role, "IMEX", "IMPORTATEUR"));
    }

    private static bool MatchesProfile(string? value, params string[] expectedValues)
    {
        var normalizedValue = NormalizeCode(value);
        return expectedValues.Any(expected => normalizedValue == expected || normalizedValue.Contains(expected));
    }

    private static bool CodesEqual(string? left, string right)
    {
        var normalizedLeft = NormalizeCode(left);
        var normalizedRight = NormalizeCode(right);

        return string.Equals(normalizedLeft, normalizedRight, StringComparison.OrdinalIgnoreCase)
            || (!string.IsNullOrWhiteSpace(normalizedRight)
                && normalizedLeft.Contains(normalizedRight, StringComparison.OrdinalIgnoreCase));
    }

    private static string NormalizeCode(string? value)
    {
        return value?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    public async Task<DossierDto> CreateDossierAsync(CreateDossierDto createDossierDto)
    {
        _logger.LogInformation("DÃ©but de la crÃ©ation du dossier");
        
        var command = _mapper.Map<CreateDossierCommand>(createDossierDto);
        var dossierId = await _mediator.Send(command);
        _logger.LogInformation("Dossier crÃ©Ã© avec l'ID: {DossierId}", dossierId);
        
        var query = new GetDossierByIdQuery((Guid)dossierId);
        var dossier = (DossierDto)await _mediator.Send(query);
        _logger.LogInformation("Dossier rÃ©cupÃ©rÃ© avec succÃ¨s");
        
        return dossier;
    }

    public async Task<DossierDto> UpdateDossierAsync(DossierDto dossierDto)
    {
        ValidateDossierData(dossierDto);

        if (!string.IsNullOrWhiteSpace(dossierDto.Departement))
        {
            var departementCode = await _referentielValidator.ResolveDepartementCodeAsync(dossierDto.Departement);
            if (string.IsNullOrWhiteSpace(departementCode))
                throw new ArgumentException($"Le département '{dossierDto.Departement}' n'existe pas dans le référentiel.");

            dossierDto.Departement = departementCode;
        }

        var dossier = await _repository.GetByIdAsync(dossierDto.ID);
        if (dossier == null)
            throw new KeyNotFoundException($"Dossier non trouvÃ© avec l'ID : {dossierDto.ID}");

        if (dossier.Etat == DossierEtatCodes.SoumisLegacy ||
            dossier.Etat == DossierEtatCodes.ModificationSoumiseLegacy ||
            dossier.Etat == DossierEtatCodes.RefuseLegacy ||
            dossier.Etat == DossierEtatCodes.RefuseSecondaireLegacy)
        {
            throw new InvalidOperationException("Ce dossier n'est pas editable dans son etat actuel.");
        }

        var primary = dossierDto.ModeDeTransport!.Trim().ToUpperInvariant();
        if ((primary is "MM" or "MULTIMODAL") &&
            !string.Equals(dossier.ModeDeTransport, primary, StringComparison.OrdinalIgnoreCase))
            throw new ArgumentException("Sélectionnez un mode de transport principal concret.");

        if (!await _referentielValidator.ModuleExistsAsync(primary))
            throw new ArgumentException("Le mode de transport principal est inconnu.");

        // An omitted field preserves existing selections for older clients. An empty code clears it.
        var secondary = await DiTransportValidation.ValidateSecondaryAsync(
            _referentielValidator, primary,
            dossierDto.ModeDeTransportSecondaire ?? dossier.ModeSecondaire?.CodeModeTransport);

        dossierDto.ModeDeTransport = primary;
        _mapper.Map(dossierDto, dossier);
        dossier.SetModeSecondaire(secondary);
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
                throw new Exception("Dossier non trouvÃ©");

            if (!string.IsNullOrEmpty(dossier.NoDossier))
            {
                dossier.Etat = DossierEtatCodes.SoumisLegacy;
                await _repository.UpdateAsync(dossier);
                return dossier.NoDossier;
            }

            return await _numberGenerator.GenerateDossierNumberAndUpdateStatusAsync(dossier);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erreur lors de la gÃ©nÃ©ration du numÃ©ro de dossier pour l'ID: {DossierId}", dossierId);
            throw;
        }
    }
}








