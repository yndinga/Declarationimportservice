using MediatR;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.Queries;

public record GetCommandesByDossierQuery(Guid DossierId) : IRequest<IEnumerable<CommandeDetailDto>>;

public class GetCommandesByDossierQueryHandler : IRequestHandler<GetCommandesByDossierQuery, IEnumerable<CommandeDetailDto>>
{
    private readonly ICommandeRepository _commandeRepository;
    private readonly IMapper _mapper;

    public GetCommandesByDossierQueryHandler(ICommandeRepository commandeRepository, IMapper mapper)
    {
        _commandeRepository = commandeRepository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<CommandeDetailDto>> Handle(GetCommandesByDossierQuery request, CancellationToken cancellationToken)
    {
        var dossier = await _commandeRepository.GetByDossierAsync(request.DossierId);
        if (dossier == null)
        {
            return new List<CommandeDetailDto>();
        }

        return _mapper.Map<IEnumerable<CommandeDetailDto>>(new[] { dossier });
    }
} 