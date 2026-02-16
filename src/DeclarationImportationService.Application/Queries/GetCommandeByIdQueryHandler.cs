using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using DeclarationImportationService.Application.Exceptions;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;

namespace DeclarationImportationService.Application.Queries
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