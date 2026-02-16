namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Interfaces;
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

    public CreateDossierCommandHandler(
        IDossierRepository repository,
        IMapper mapper,
        IReferentielValidator referentielValidator)
    {
        _repository = repository;
        _mapper = mapper;
        _referentielValidator = referentielValidator;
    }

    public async Task<Guid> Handle(CreateDossierCommand command, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrWhiteSpace(command.Departement) && !await _referentielValidator.DepartementExistsAsync(command.Departement, cancellationToken))
            throw new ArgumentException($"Le code département '{command.Departement}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/departements.");

        if (!string.IsNullOrWhiteSpace(command.Module) && !await _referentielValidator.ModuleExistsAsync(command.Module, cancellationToken))
            throw new ArgumentException($"Le code module '{command.Module}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/modules.");

        if (!string.IsNullOrWhiteSpace(command.ImportateurPays) && !await _referentielValidator.PaysExistsAsync(command.ImportateurPays, cancellationToken))
            throw new ArgumentException($"Le code pays importateur '{command.ImportateurPays}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/pays.");

        if (!string.IsNullOrWhiteSpace(command.ExportateurPays) && !await _referentielValidator.PaysExistsAsync(command.ExportateurPays, cancellationToken))
            throw new ArgumentException($"Le code pays exportateur '{command.ExportateurPays}' n'existe pas dans le référentiel. Vérifiez GET /api/v1/referentiel/pays.");

        var dossier = _mapper.Map<Dossier>(command);
        var result = await _repository.AddAsync(dossier);
        return result.ID;
    }
} 