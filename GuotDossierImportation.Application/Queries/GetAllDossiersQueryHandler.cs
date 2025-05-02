namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;
using AutoMapper;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

public class GetAllDossiersQueryHandler : IQueryHandler<GetAllDossiersQuery, IEnumerable<DossierDto>>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;

    public GetAllDossiersQueryHandler(
        IDossierRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IEnumerable<DossierDto>> Handle(GetAllDossiersQuery query, CancellationToken cancellationToken)
    {
        var dossiers = await _repository.GetAllAsync(false);
        return _mapper.Map<IEnumerable<DossierDto>>(dossiers);
    }
} 