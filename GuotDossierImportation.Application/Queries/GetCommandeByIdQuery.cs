using MediatR;
using GuotDossierImportation.Application.Common.Exceptions;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;
using AutoMapper;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace GuotDossierImportation.Application.Queries;

public record GetCommandeByIdQuery(Guid Id) : IRequest<CommandeDetailDto>;

public class GetCommandeByIdQueryHandler : IRequestHandler<GetCommandeByIdQuery, CommandeDetailDto>
{
    private readonly ICommandeRepository _commandeRepository;
    private readonly IMapper _mapper;

    public GetCommandeByIdQueryHandler(ICommandeRepository commandeRepository, IMapper mapper)
    {
        _commandeRepository = commandeRepository;
        _mapper = mapper;
    }

    public async Task<CommandeDetailDto> Handle(GetCommandeByIdQuery request, CancellationToken cancellationToken)
    {
        var commande = await _commandeRepository.GetByIdWithDetailsAsync(request.Id);
        if (commande == null)
        {
            throw new NotFoundException(nameof(commande), request.Id);
        }

        return _mapper.Map<CommandeDetailDto>(commande);
    }
} 