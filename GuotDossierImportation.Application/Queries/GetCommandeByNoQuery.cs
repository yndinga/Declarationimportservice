using MediatR;
using GuotDossierImportation.Application.DTOs;
using GuotDossierImportation.Application.Interfaces;
using GuotDossierImportation.Application.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace GuotDossierImportation.Application.Queries;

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