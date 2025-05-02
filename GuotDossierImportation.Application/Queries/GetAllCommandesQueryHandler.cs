using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using AutoMapper;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Domain.Interfaces;

namespace GuotDossierImportation.Application.Queries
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