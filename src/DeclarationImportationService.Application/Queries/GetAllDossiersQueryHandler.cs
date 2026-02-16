namespace DeclarationImportationService.Application.Queries;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;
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