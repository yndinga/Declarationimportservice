namespace GuotDossierImportation.Application.Commands;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Domain.Interfaces;
using GuotDossierImportation.Domain.Models;
using AutoMapper;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

public class CreateDossierCommandHandler : ICommandHandler<CreateDossierCommand, Guid>, IRequestHandler<CreateDossierCommand, Guid>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;

    public CreateDossierCommandHandler(
        IDossierRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateDossierCommand command, CancellationToken cancellationToken)
    {
        var dossier = _mapper.Map<Dossier>(command);
        var result = await _repository.AddAsync(dossier);
        return result.ID;
    }
} 