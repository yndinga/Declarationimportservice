namespace GuotDossierImportation.Application.Queries;

using GuotDossierImportation.Application.Common.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;
using AutoMapper;
using System.Threading;
using System.Threading.Tasks;

public class GetLastDossierQueryHandler : IQueryHandler<GetLastDossierQuery, DossierDto>
{
    private readonly IDossierRepository _repository;
    private readonly IMapper _mapper;

    public GetLastDossierQueryHandler(
        IDossierRepository repository,
        IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<DossierDto> Handle(GetLastDossierQuery query, CancellationToken cancellationToken)
    {
        var dossier = await _repository.GetLastDossierAsync();
        if (dossier == null)
            throw new NotFoundException("Aucun dossier trouvé");

        return _mapper.Map<DossierDto>(dossier);
    }
} 