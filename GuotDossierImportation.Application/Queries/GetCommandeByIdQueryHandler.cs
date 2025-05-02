using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using GuotDossierImportation.Application.Exceptions;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;

namespace GuotDossierImportation.Application.Queries
{
    public class GetCommandeByIdQueryHandler : IRequestHandler<GetCommandeByIdQuery, CommandeDto>
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;

        public GetCommandeByIdQueryHandler(ICommandeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CommandeDto> Handle(GetCommandeByIdQuery request, CancellationToken cancellationToken)
        {
            var commande = await _repository.GetByIdWithDetailsAsync(request.Id);
            if (commande == null)
            {
                throw new NotFoundException($"Commande avec l'ID {request.Id} non trouvée");
            }

            return _mapper.Map<CommandeDto>(commande);
        }
    }
} 