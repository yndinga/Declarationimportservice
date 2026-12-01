namespace DeclarationImportationService.Application.Commands;

using DeclarationImportationService.Application.Common.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Interfaces;
using DeclarationImportationService.Domain.Models;
using AutoMapper;
using System;
using System.Threading;
using System.Threading.Tasks;

public class CreateCommandeCommandHandler : ICommandHandler<CreateCommandeCommand, Guid>
{
    private readonly ICommandeRepository _repository;
    private readonly IDossierRepository _dossierRepository;
    private readonly IDeviseRepository _deviseRepository;
    private readonly IIncotermRepository _incotermRepository;
    private readonly ICommandeCurrencyCalculationService _currencyCalculationService;
    private readonly IMapper _mapper;

    public CreateCommandeCommandHandler(
        ICommandeRepository repository,
        IDossierRepository dossierRepository,
        IDeviseRepository deviseRepository,
        IIncotermRepository incotermRepository,
        ICommandeCurrencyCalculationService currencyCalculationService,
        IMapper mapper)
    {
        _repository = repository;
        _dossierRepository = dossierRepository;
        _deviseRepository = deviseRepository;
        _incotermRepository = incotermRepository;
        _currencyCalculationService = currencyCalculationService;
        _mapper = mapper;
    }

    public async Task<Guid> Handle(CreateCommandeCommand command, CancellationToken cancellationToken)
    {
        Console.WriteLine("Début du traitement de la commande...");
        Console.WriteLine($"DossierId: {command.DossierId}");
        Console.WriteLine($"NoFacture: {command.NoFacture}");
        Console.WriteLine($"Intitule: {command.Intitule}");

        if (command == null)
            throw new ArgumentNullException(nameof(command), "La commande ne peut pas être null");

        if (string.IsNullOrWhiteSpace(command.NoFacture))
            throw new ValidationException("Le numéro de facture est obligatoire");

        if (string.IsNullOrWhiteSpace(command.Intitule))
            throw new ValidationException("L'intitulé est obligatoire");

        if (string.IsNullOrWhiteSpace(command.Devise))
            throw new ValidationException("La devise est obligatoire.");

        var deviseExists = await _deviseRepository.ExistsByCodeAsync(command.Devise.Trim());
        if (!deviseExists)
            throw new ValidationException($"La devise '{command.Devise}' n'existe pas dans le référentiel. Consultez GET /api/v1/referentiel/devises pour la liste des codes valides (ex: EUR, USD, XOF).");

        if (string.IsNullOrWhiteSpace(command.Incoterm))
            throw new ValidationException("L'Incoterm est obligatoire.");

        var incotermExists = await _incotermRepository.ExistsByCodeAsync(command.Incoterm.Trim());
        if (!incotermExists)
            throw new ValidationException($"L'Incoterm '{command.Incoterm}' n'existe pas dans le référentiel. Consultez GET /api/v1/referentiel/incoterms pour la liste des codes valides (ex: FOB, CIF).");

        return await _repository.ExecuteInTransactionAsync(async () =>
        {
            Console.WriteLine("Début de la création de la commande...");
            var dossier = await _dossierRepository.GetByIdAsync(command.DossierId, includeDetails: true);
            if (dossier == null)
            {
                Console.WriteLine($"Dossier non trouvé avec l'ID : {command.DossierId}");
                throw new NotFoundException($"Le dossier avec l'ID {command.DossierId} n'a pas été trouvé", command.DossierId);
            }

            // Validation: Un dossier ne peut avoir qu'une seule commande
            if (dossier.Commandes != null && dossier.Commandes.Any())
            {
                throw new ValidationException("Un dossier ne peut avoir qu'une seule commande. Ce dossier possède déjà une commande.");
            }

            Console.WriteLine($"Dossier trouvé avec l'ID : {dossier.ID}");

            var commande = _mapper.Map<Commande>(command);
            if (commande == null)
                throw new MappingException("Erreur lors du mapping de la commande");

            if (commande.ID == Guid.Empty)
                commande.ID = Guid.NewGuid();

            await _currencyCalculationService.ApplyAsync(commande, cancellationToken);

            Console.WriteLine("Mapping de la commande effectué");

            var result = await _repository.AddAsync(commande);
            if (result == null)
                throw new DatabaseException("Erreur lors de l'ajout de la commande dans la base de données");

            Console.WriteLine($"Commande créée avec l'ID : {result.ID}");

            // Logique métier : transports potentiellement multimodaux.
            // Règle : si un champ est vide (ou placeholder Swagger "string"), on ignore le transport.
            try
            {
                static string? Normalize(string? value)
                {
                    var v = value?.Trim();
                    if (string.IsNullOrWhiteSpace(v)) return null;
                    // Swagger UI met souvent "string" par défaut : on l'ignore
                    if (string.Equals(v, "string", StringComparison.OrdinalIgnoreCase)) return null;
                    return v;
                }

                var portEmb = Normalize(command.PortEmbarquement);
                var portDeb = Normalize(command.PortDebarquement);
                if (portEmb != null || portDeb != null)
                {
                    if (portEmb == null || portDeb == null)
                        throw new ValidationException("Transport maritime incomplet : PortEmbarquement et PortDebarquement doivent être renseignés ensemble.");

                    Console.WriteLine($"Ajout des ports : Embarquement={portEmb}, Débarquement={portDeb}");
                    await _repository.AddMaritimeAsync(new Maritime
                    {
                        CommandeId = result.ID,
                        PortEmbarquement = portEmb,
                        PortDebarquement = portDeb,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    });
                    Console.WriteLine("Transport maritime ajouté");
                }

                var aerEmb = Normalize(command.AeroportEmbarquement);
                var aerDeb = Normalize(command.AeroportDebarquement);
                if (aerEmb != null || aerDeb != null)
                {
                    if (aerEmb == null || aerDeb == null)
                        throw new ValidationException("Transport aérien incomplet : AeroportEmbarquement et AeroportDebarquement doivent être renseignés ensemble.");

                    Console.WriteLine($"Ajout des aéroports : Embarquement={aerEmb}, Débarquement={aerDeb}");
                    await _repository.AddAerienAsync(new Aerien
                    {
                        CommandeId = result.ID,
                        AeroportEmbarquement = aerEmb,
                        AeroportDebarquement = aerDeb,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    });
                    Console.WriteLine("Transport aérien ajouté");
                }

                var route = Normalize(command.RouteNationale);
                if (route != null)
                {
                    Console.WriteLine($"Ajout de la route nationale : {route}");
                    await _repository.AddRoutierAsync(new Routier
                    {
                        CommandeId = result.ID,
                        RouteNationale = route,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    });
                    Console.WriteLine("Transport routier ajouté");
                }

                var fluvEmb = Normalize(command.FleuveEmbarquement);
                var fluvDeb = Normalize(command.FleuveDebarquement);
                if (fluvEmb != null || fluvDeb != null)
                {
                    if (fluvEmb == null || fluvDeb == null)
                        throw new ValidationException("Transport fluvial incomplet : FleuveEmbarquement et FleuveDebarquement doivent être renseignés ensemble.");

                    Console.WriteLine($"Ajout des fleuves : Embarquement={fluvEmb}, Débarquement={fluvDeb}");
                    await _repository.AddFluvialAsync(new Fluvial
                    {
                        CommandeId = result.ID,
                        FleuveEmbarquement = fluvEmb,
                        FleuveDebarquement = fluvDeb,
                        CreerLe = DateTime.Now,
                        ModifierLe = DateTime.Now
                    });
                    Console.WriteLine("Transport fluvial ajouté");
                }
            }
            catch (ValidationException)
            {
                throw;
            }
            catch (Exception ex)
            {
                throw new TransportException("Erreur lors de l'ajout des informations de transport", ex);
            }

            try
            {
                await _repository.SaveChangesAsync();
                Console.WriteLine("Sauvegarde des modifications...");
            }
            catch (Exception ex)
            {
                throw new DatabaseException("Erreur lors de la sauvegarde des modifications", ex);
            }

            Console.WriteLine("Transaction validée avec succès");

            // Vérification après sauvegarde
            var commandeVerifiee = await _repository.GetByIdWithDetailsAsync(result.ID);
            if (commandeVerifiee == null)
                throw new VerificationException($"La commande créée avec l'ID {result.ID} n'a pas été trouvée lors de la vérification");

            Console.WriteLine($"Vérification après sauvegarde - Commande ID: {commandeVerifiee.ID}");
            
            if (commandeVerifiee.Maritime != null)
                Console.WriteLine($"Transport maritime ajouté - Ports: {commandeVerifiee.Maritime.PortEmbarquement} -> {commandeVerifiee.Maritime.PortDebarquement}");
            
            if (commandeVerifiee.Aerien != null)
                Console.WriteLine($"Transport aérien ajouté - Aéroports: {commandeVerifiee.Aerien.AeroportEmbarquement} -> {commandeVerifiee.Aerien.AeroportDebarquement}");
            
            if (commandeVerifiee.Routier != null)
                Console.WriteLine($"Transport routier ajouté - Route: {commandeVerifiee.Routier.RouteNationale}");
            
            if (commandeVerifiee.Fluvial != null)
                Console.WriteLine($"Transport fluvial ajouté - Fleuves: {commandeVerifiee.Fluvial.FleuveEmbarquement} -> {commandeVerifiee.Fluvial.FleuveDebarquement}");

            return result.ID;
        });
    }
} 
