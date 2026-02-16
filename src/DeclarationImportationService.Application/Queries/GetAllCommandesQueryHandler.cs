using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Domain.Interfaces;

namespace DeclarationImportationService.Application.Queries
{
    public class GetAllCommandesQueryHandler : IRequestHandler<GetAllCommandesQuery, IEnumerable<CommandeDto>>
    {
        private readonly ICommandeRepository _repository;
        private readonly IMapper _mapper;

        public GetAllCommandesQueryHandler(ICommandeRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<CommandeDto>> Handle(GetAllCommandesQuery request, CancellationToken cancellationToken)
        {
            var commandes = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CommandeDto>>(commandes);
        }
    }
} 