using System.Text.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models.Referentiel;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace DeclarationImportationService.Infrastructure.Messaging;

public sealed class ReferentielInitialSyncHostedService : IHostedService
{
    public const string HttpClientName = "ReferentielService";

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ReferentielMessagingOptions _options;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ReferentielInitialSyncHostedService> _logger;
    private CancellationTokenSource? _syncCts;
    private Task? _syncTask;

    public ReferentielInitialSyncHostedService(
        IServiceScopeFactory scopeFactory,
        IHttpClientFactory httpClientFactory,
        IOptions<ReferentielMessagingOptions> options,
        IConfiguration configuration,
        ILogger<ReferentielInitialSyncHostedService> logger)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _options = options.Value;
        _configuration = configuration;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        if (!_options.InitialSyncOnStartup)
            return Task.CompletedTask;

        _syncCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _syncTask = Task.Run(
            async () =>
            {
                try
                {
                    await RunInitialSyncAsync(_syncCts.Token);
                }
                catch (OperationCanceledException) when (_syncCts.IsCancellationRequested)
                {
                    _logger.LogInformation("Synchronisation initiale du referentiel annulee.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Echec global de la synchronisation initiale du referentiel.");
                }
            },
            CancellationToken.None);

        return Task.CompletedTask;
    }

    private async Task RunInitialSyncAsync(CancellationToken cancellationToken)
    {

        _logger.LogInformation("Synchronisation initiale du référentiel depuis {BaseUrl}…", _options.ReferentielServiceBaseUrl);

        var http = _httpClientFactory.CreateClient(HttpClientName);
        AddServiceBearerToken(http);
        var baseUrl = _options.ReferentielServiceBaseUrl.TrimEnd('/');

        await using var scope = _scopeFactory.CreateAsyncScope();
        var sync = scope.ServiceProvider.GetRequiredService<IReferentielSyncService>();

        foreach (var entry in ReferentielSyncCatalog.All)
        {
            try
            {
                var route = entry.ApiRoute == "pays" ? "pays" : entry.ApiRoute;
                var response = await http.GetAsync($"{baseUrl}/api/{route}", cancellationToken);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogWarning(
                        "Sync initiale ignorée pour {Route} : HTTP {StatusCode}",
                        route,
                        (int)response.StatusCode);
                    continue;
                }

                var json = await response.Content.ReadAsStringAsync(cancellationToken);
                using var document = JsonDocument.Parse(json);
                var count = 0;

                foreach (var element in document.RootElement.EnumerateArray())
                {
                    if (!element.TryGetProperty("id", out var idProperty))
                        continue;

                    var id = idProperty.GetGuid();
                    await UpsertEntryAsync(sync, entry, id, element.GetRawText(), cancellationToken);
                    count++;
                }

                _logger.LogInformation("Sync initiale {Route} : {Count} enregistrement(s).", route, count);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Échec sync initiale pour {Route}.", entry.ApiRoute);
            }
        }

        _logger.LogInformation("Synchronisation initiale du référentiel terminée.");
    }

    private void AddServiceBearerToken(HttpClient http)
    {
        var jwtSection = _configuration.GetSection("Jwt");
        var signingKey = jwtSection["SigningKey"];
        if (string.IsNullOrWhiteSpace(signingKey))
            return;

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            issuer: jwtSection["Issuer"],
            audience: jwtSection["Audience"],
            claims:
            [
                new Claim(ClaimTypes.Name, "DeclarationImportationService"),
                new Claim("organisationCode", "SYSTEM"),
                new Claim("organisationType", "SYSTEM")
            ],
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: credentials);

        http.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", new JwtSecurityTokenHandler().WriteToken(token));
    }

    public async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_syncTask is null)
            return;

        _syncCts?.Cancel();

        try
        {
            await Task.WhenAny(_syncTask, Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken));
        }
        catch (OperationCanceledException)
        {
        }
        finally
        {
            _syncCts?.Dispose();
        }
    }

    private static Task UpsertEntryAsync(
        IReferentielSyncService sync,
        ReferentielSyncEntry entry,
        Guid id,
        string payloadJson,
        CancellationToken ct)
    {
        if (entry.LocalType == typeof(Pays))
            return sync.UpsertPaysFromJsonAsync(id, payloadJson, ct);

        return entry.LocalType.Name switch
        {
            nameof(Aeroport) => sync.UpsertFromJsonAsync<Aeroport>(id, payloadJson, ct),
            nameof(BureauDouanes) => sync.UpsertFromJsonAsync<BureauDouanes>(id, payloadJson, ct),
            nameof(CarnetAdresse) => sync.UpsertFromJsonAsync<CarnetAdresse>(id, payloadJson, ct),
            nameof(CategorieTarifaire) => sync.UpsertFromJsonAsync<CategorieTarifaire>(id, payloadJson, ct),
            nameof(ChapitreTarifaire) => sync.UpsertFromJsonAsync<ChapitreTarifaire>(id, payloadJson, ct),
            nameof(Corridor) => sync.UpsertFromJsonAsync<Corridor>(id, payloadJson, ct),
            nameof(Departement) => sync.UpsertFromJsonAsync<Departement>(id, payloadJson, ct),
            nameof(Devise) => sync.UpsertFromJsonAsync<Devise>(id, payloadJson, ct),
            nameof(Etat) => sync.UpsertFromJsonAsync<Etat>(id, payloadJson, ct),
            nameof(DivisionTarifaire) => sync.UpsertFromJsonAsync<DivisionTarifaire>(id, payloadJson, ct),
            nameof(Incoterm) => sync.UpsertFromJsonAsync<Incoterm>(id, payloadJson, ct),
            nameof(IncotermModule) => sync.UpsertFromJsonAsync<IncotermModule>(id, payloadJson, ct),
            nameof(ModeDeTransport) => sync.UpsertFromJsonAsync<ModeDeTransport>(id, payloadJson, ct),
            nameof(Port) => sync.UpsertFromJsonAsync<Port>(id, payloadJson, ct),
            nameof(PositionTarifaire) => sync.UpsertFromJsonAsync<PositionTarifaire>(id, payloadJson, ct),
            nameof(Route) => sync.UpsertFromJsonAsync<Route>(id, payloadJson, ct),
            nameof(RouteNationale) => sync.UpsertFromJsonAsync<RouteNationale>(id, payloadJson, ct),
            nameof(Section) => sync.UpsertFromJsonAsync<Section>(id, payloadJson, ct),
            nameof(SectionTarifaire) => sync.UpsertFromJsonAsync<SectionTarifaire>(id, payloadJson, ct),
            nameof(TauxDeChange) => sync.UpsertFromJsonAsync<TauxDeChange>(id, payloadJson, ct),
            nameof(Troncon) => sync.UpsertFromJsonAsync<Troncon>(id, payloadJson, ct),
            nameof(TypeTransport) => sync.UpsertFromJsonAsync<TypeTransport>(id, payloadJson, ct),
            nameof(UniteDeChargement) => sync.UpsertFromJsonAsync<UniteDeChargement>(id, payloadJson, ct),
            nameof(UniteStatistique) => sync.UpsertFromJsonAsync<UniteStatistique>(id, payloadJson, ct),
            _ => throw new InvalidOperationException($"Type référentiel non géré : {entry.LocalType.Name}.")
        };
    }
}
