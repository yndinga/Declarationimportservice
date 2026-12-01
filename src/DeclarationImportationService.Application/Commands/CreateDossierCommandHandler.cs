namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Application.Services;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

public class CreateDossierCommandHandler : ICommandHandler<CreateDossierCommand, Guid>, IRequestHandler<CreateDossierCommand, Guid>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;
    private readonly IReferentielValidator _referentielValidator;
    private readonly ICurrentUserService _currentUser;

    public CreateDossierCommandHandler(
        IDossierRepository repository,
        IMapper mapper,
        IReferentielValidator referentielValidator,
        ICurrentUserService currentUser)
    {
        _repository = repository;
        _mapper = mapper;
        _referentielValidator = referentielValidator;
        _currentUser = currentUser;
    }

    public async Task<Guid> Handle(CreateDossierCommand command, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(command.Departement))
        {
            var departementCode = await _referentielValidator.ResolveDepartementCodeAsync(command.Departement, cancellationToken);
            if (string.IsNullOrWhiteSpace(departementCode))
                throw new ArgumentException($"Le code département '{command.Departement}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/departements.");

            command.Departement = departementCode;
        }

        if (string.IsNullOrWhiteSpace(command.Regime))
            throw new ArgumentException("Le regime de declaration est obligatoire.");

        var regime = command.Regime.Trim().ToUpperInvariant();
        if (regime != "ASI" && regime != "DI")
            throw new ArgumentException("Le regime de declaration doit etre 'ASI' ou 'DI'.");

        if (string.IsNullOrWhiteSpace(command.ModeDeTransport))
            throw new ArgumentException("Le mode de transport est obligatoire.");

        if (!await _referentielValidator.ModuleExistsAsync(command.ModeDeTransport, cancellationToken))
            throw new ArgumentException($"Le mode de transport '{command.ModeDeTransport}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/modes-transport.");

        command.ImportateurPays = NormalizeRequiredCode(command.ImportateurPays, "Le pays importateur est obligatoire.");
        command.ExportateurPays = NormalizeRequiredCode(command.ExportateurPays, "Le pays exportateur est obligatoire.");

        if (!await _referentielValidator.PaysExistsAsync(command.ImportateurPays, cancellationToken))
            throw new ArgumentException($"Le code pays importateur '{command.ImportateurPays}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/pays.");

        if (!await _referentielValidator.PaysExistsAsync(command.ExportateurPays, cancellationToken))
            throw new ArgumentException($"Le code pays exportateur '{command.ExportateurPays}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/pays.");

        command.ModeDeTransport = command.ModeDeTransport.Trim().ToUpperInvariant();
        if (command.ModeDeTransport is "MM" or "MULTIMODAL")
            throw new ArgumentException("Sélectionnez un mode de transport principal concret.");

        var secondary = await DiTransportValidation.ValidateSecondaryAsync(
            _referentielValidator, command.ModeDeTransport, command.ModeDeTransportSecondaire, cancellationToken);
        var dossier = _mapper.Map<Dossier>(command);
        dossier.SetModeSecondaire(secondary);
        dossier.Regime = regime;
        dossier.OCRE = ResolveOrganisationCode();
        dossier.PCRE = ResolveCreatorCode(command);
        var result = await _repository.AddAsync(dossier);
        return result.ID;
    }

    private string ResolveOrganisationCode()
    {
        if (string.IsNullOrWhiteSpace(_currentUser.OrganisationCode))
            throw new InvalidOperationException("Le code de l'organisation connectee est introuvable.");

        var code = _currentUser.OrganisationCode.Trim().ToUpperInvariant();
        if (code.Length > Dossier.OcreMaxLength)
            throw new ArgumentException($"Le code organisation createur (OCRE) ne doit pas depasser {Dossier.OcreMaxLength} caracteres.");
        return code;
    }

    private string ResolveCreatorCode(CreateDossierCommand command)
    {
        if (MatchesRole(_currentUser.OrganisationType, "TRAN", "TRANSITAIRE"))
            return "TRAN";

        if (MatchesRole(_currentUser.OrganisationType, "IMEX", "IMPORTATEUR"))
            return "IMEX";

        var roles = _currentUser.Roles;
        if (roles.Any(role => MatchesRole(role, "TRAN", "TRANSITAIRE")))
            return "TRAN";

        if (roles.Any(role => MatchesRole(role, "IMEX", "IMPORTATEUR")))
            return "IMEX";

        var organisationCode = ResolveOrganisationCode();
        if (!string.IsNullOrWhiteSpace(command.Transitaire))
        {
            var transitaireCode = command.Transitaire.Trim().ToUpperInvariant();
            return string.Equals(organisationCode, transitaireCode, StringComparison.OrdinalIgnoreCase)
                ? "TRAN"
                : "IMEX";
        }

        throw new InvalidOperationException(
            "Le profil createur doit etre un transitaire (TRAN) ou un importateur (IMEX).");
    }

    private static bool MatchesRole(string role, params string[] expectedValues)
    {
        var normalizedRole = role.Trim().ToUpperInvariant();
        return expectedValues.Any(expected =>
            normalizedRole == expected || normalizedRole.Contains(expected, StringComparison.Ordinal));
    }

    private static string NormalizeRequiredCode(string? value, string errorMessage)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException(errorMessage);

        return value.Trim().ToUpperInvariant();
    }
} 
