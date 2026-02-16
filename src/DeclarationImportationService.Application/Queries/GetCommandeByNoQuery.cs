using MediatR;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace DeclarationImportationService.Application.Queries;

public class GetCommandeByNoQuery : IRequest<CommandeDetailDto>
{
    public string NoCommande { get; set; }

    public GetCommandeByNoQuery(string noCommande)
    {
        NoCommande = noCommande;
    }
}

public class GetCommandeByNoQueryHandler : IRequestHandler<GetCommandeByNoQuery, CommandeDetailDto>
{
    private readonly ICommandeService _commandeService;

    public GetCommandeByNoQueryHandler(ICommandeService commandeService)
    {
        _commandeService = commandeService;
    }

    public async Task<CommandeDetailDto> Handle(GetCommandeByNoQuery request, CancellationToken cancellationToken)
    {
        var commande = await _commandeService.GetByNoCommandeAsync(request.NoCommande);
        if (commande == null)
        {
            throw new NotFoundException($"Commande non trouvée avec le numéro : {request.NoCommande}");
        }
        return commande;
    }
} 