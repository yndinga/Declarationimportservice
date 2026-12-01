namespace DeclarationImportationService.Infrastructure.Services;

using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

public class VisaDossierSagaService : IVisaDossierSagaService
{
    private const string PartenaireBanque = "BANQUE";
    private const string PartenaireDdci = "DDCI";
    private const string PartenaireDgci = "DGCI";
    private const string PartenaireDgmc = "DGMC";
    private const string OrganisationDgci = "SEG0004551";
    private const string OrganisationDdci = "SEG0004552";
    private const string OrganisationDgmc = "SEG0004553";
    private static readonly IReadOnlyDictionary<string, string> BanqueOrganisationCodes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        ["BCB"] = "SEG0004580",
        ["BCP"] = "SEG0004581",
        ["BIC"] = "SEG0004582",
        ["BCI"] = "SEG0004583",
        ["BOA"] = "SEG0004584",
        ["BESCA"] = "SEG0004585",
        ["MUCODEC"] = "SEG0004586",
        ["BGFI"] = "SEG0004587",
        ["BPC"] = "SEG0004588",
        ["ECOBANK"] = "SEG0004589"
    };

    private readonly DossierDbContext _context;
    private readonly ILogger<VisaDossierSagaService> _logger;

    public VisaDossierSagaService(DossierDbContext context, ILogger<VisaDossierSagaService> logger)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task RouteDossierVersVisasAsync(Dossier dossier, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(dossier);

        var regime = Normalize(dossier.Regime);
        var visas = BuildVisaRequests(dossier, regime).ToList();
        if (visas.Count == 0)
        {
            _logger.LogWarning(
                "Aucun visa genere pour le dossier {DossierId}. Regime: {Regime}",
                dossier.ID,
                dossier.Regime);
            return;
        }

        var existingVisas = await _context.Sets.VisaDossiers
            .Where(visa => visa.DossierId == dossier.ID)
            .ToListAsync(cancellationToken);

        var existingKeys = existingVisas
            .Select(visa => BuildKey(visa.Partenaire, visa.Organisation))
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var now = DateTime.UtcNow;
        foreach (var visa in existingVisas)
        {
            visa.VisaOK = false;
            visa.Message = null;
            visa.Licence = null;
            visa.VisaContenue = null;
            visa.Timestamp = now;
        }

        var newVisas = visas
            .Where(visa => !existingKeys.Contains(BuildKey(visa.Partenaire, visa.Organisation)))
            .Select(visa => new VisaDossier
            {
                DossierId = dossier.ID,
                Partenaire = visa.Partenaire,
                Organisation = visa.Organisation,
                VisaOK = false,
                Message = null,
                Timestamp = now
            })
            .ToList();

        if (newVisas.Count > 0)
        {
            await _context.Sets.VisaDossiers.AddRangeAsync(newVisas, cancellationToken);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation(
            "{VisaCount} visas crees ou reinitialises pour le dossier {DossierId} via la saga de routage.",
            existingVisas.Count + newVisas.Count,
            dossier.ID);
    }

    private static IEnumerable<VisaRequest> BuildVisaRequests(Dossier dossier, string regime)
    {
        var banques = dossier.Commandes
            .Select(commande => NormalizeBanqueOrganisation(commande.DomicilBanque))
            .Where(banque => !string.IsNullOrWhiteSpace(banque))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .Select(banque => new VisaRequest(PartenaireBanque, banque));

        return regime switch
        {
            "ASI" => new[]
                {
                    new VisaRequest(PartenaireDgci, OrganisationDgci),
                    new VisaRequest(PartenaireDgmc, OrganisationDgmc)
                }
                .Concat(banques),
            _ => new[] { new VisaRequest(PartenaireDdci, OrganisationDdci) }
                .Concat(banques)
        };
    }

    private static string BuildKey(string? partenaire, string? organisation)
    {
        return $"{Normalize(partenaire)}|{Normalize(organisation)}";
    }

    private static string Normalize(string? value)
    {
        return value?.Trim().ToUpperInvariant() ?? string.Empty;
    }

    private static string NormalizeBanqueOrganisation(string? value)
    {
        var banque = Normalize(value);
        return BanqueOrganisationCodes.TryGetValue(banque, out var organisationCode)
            ? organisationCode
            : banque;
    }

    private sealed record VisaRequest(string Partenaire, string Organisation);
}


