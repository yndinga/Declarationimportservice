namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;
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