namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using AutoMapper;
using System;
using System.Threading;
using System.Threading.Tasks;

public class UpdateCommandeCommandHandler : ICommandHandler<UpdateCommandeCommand, bool>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IMapper _mapper;

    public UpdateCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IMapper mapper)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _mapper = mapper;
    }

    public async Task<bool> Handle(UpdateCommandeCommand command, CancellationToken cancellationToken)
    {
        return await _repository.ExecuteInTransactionAsync(async () =>
        {
            var dossier = await _dossierRepository.GetByIdAsync(command.DossierId);
            if (dossier == null)
                throw new NotFoundException("Dossier", command.DossierId);

            var existingCommande = await _repository.GetByIdWithDetailsAsync(command.Id);
            if (existingCommande == null)
                throw new NotFoundException("Commande", command.Id);

            var commande = _mapper.Map<Commande>(command);
            await _repository.UpdateAsync(commande);

            // Transports potentiellement multimodaux.
            // Règle : si c'est vide (ou placeholder Swagger "string"), on ne prend pas.
            static string? Normalize(string? value)
            {
                var v = value?.Trim();
                if (string.IsNullOrWhiteSpace(v)) return null;
                if (string.Equals(v, "string", StringComparison.OrdinalIgnoreCase)) return null;
                return v;
            }

            var portEmb = Normalize(command.PortEmbarquement);
            var portDeb = Normalize(command.PortDebarquement);
            if (portEmb != null || portDeb != null)
            {
                if (portEmb == null || portDeb == null)
                    throw new ValidationException("Transport maritime incomplet : PortEmbarquement et PortDebarquement doivent être renseignés ensemble.");

                if (existingCommande.Maritime != null)
                {
                    existingCommande.Maritime.PortEmbarquement = portEmb;
                    existingCommande.Maritime.PortDebarquement = portDeb;
                    await _repository.UpdateMaritimeAsync(existingCommande.Maritime);
                }
                else
                {
                    await _repository.AddMaritimeAsync(new Maritime
                    {
                        CommandeId = command.Id,
                        PortEmbarquement = portEmb,
                        PortDebarquement = portDeb
                    });
                }
            }

            var aerEmb = Normalize(command.AeroportEmbarquement);
            var aerDeb = Normalize(command.AeroportDebarquement);
            if (aerEmb != null || aerDeb != null)
            {
                if (aerEmb == null || aerDeb == null)
                    throw new ValidationException("Transport aérien incomplet : AeroportEmbarquement et AeroportDebarquement doivent être renseignés ensemble.");

                if (existingCommande.Aerien != null)
                {
                    existingCommande.Aerien.AeroportEmbarquement = aerEmb;
                    existingCommande.Aerien.AeroportDebarquement = aerDeb;
                    await _repository.UpdateAerienAsync(existingCommande.Aerien);
                }
                else
                {
                    await _repository.AddAerienAsync(new Aerien
                    {
                        CommandeId = command.Id,
                        AeroportEmbarquement = aerEmb,
                        AeroportDebarquement = aerDeb
                    });
                }
            }

            var route = Normalize(command.RouteNationale);
            if (route != null)
            {
                if (existingCommande.Routier != null)
                {
                    existingCommande.Routier.RouteNationale = route;
                    await _repository.UpdateRoutierAsync(existingCommande.Routier);
                }
                else
                {
                    await _repository.AddRoutierAsync(new Routier
                    {
                        CommandeId = command.Id,
                        RouteNationale = route
                    });
                }
            }

            var fluvEmb = Normalize(command.FleuveEmbarquement);
            var fluvDeb = Normalize(command.FleuveDebarquement);
            if (fluvEmb != null || fluvDeb != null)
            {
                if (fluvEmb == null || fluvDeb == null)
                    throw new ValidationException("Transport fluvial incomplet : FleuveEmbarquement et FleuveDebarquement doivent être renseignés ensemble.");

                if (existingCommande.Fluvial != null)
                {
                    existingCommande.Fluvial.FleuveEmbarquement = fluvEmb;
                    existingCommande.Fluvial.FleuveDebarquement = fluvDeb;
                    await _repository.UpdateFluvialAsync(existingCommande.Fluvial);
                }
                else
                {
                    await _repository.AddFluvialAsync(new Fluvial
                    {
                        CommandeId = command.Id,
                        FleuveEmbarquement = fluvEmb,
                        FleuveDebarquement = fluvDeb
                    });
                }
            }

            await _repository.SaveChangesAsync();
            return true;
        });
    }
} 