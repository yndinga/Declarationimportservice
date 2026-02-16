namespace DeclarationImportationService.Application.Queries;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;
using AutoMapper;
using System.Threading;
using System.Threading.Tasks;

public class GetDossierByNoQueryHandler : IQueryHandler<GetDossierByNoQuery, DossierDto>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;

    public GetDossierByNoQueryHandler(
        IDossierRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DossierDto> Handle(GetDossierByNoQuery query, CancellationToken cancellationToken)
    {
        var dossier = await _repository.GetByNoAsync(query.NoDossier, true);
        if (dossier == null)
            throw new NotFoundException("Dossier", query.NoDossier);

        return _mapper.Map<DossierDto>(dossier);
    }
} 