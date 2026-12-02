using DeclarationImportationService.Application;
using DeclarationImportationService.Application.Commands;
using DeclarationImportationService.Application.Common.Mappings;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Application.Common.Exceptions;
using DeclarationImportationService.Domain.Enums;
using AutoMapper;
using DeclarationImportationService.Infrastructure;
using DeclarationImportationService.Infrastructure.Data;
using DeclarationImportationService.Utilities;
using DeclarationImportationService.API.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Reflection;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using DeclarationImportationService.API;
using DeclarationImportationService.API.Json;
using DeclarationImportationService.API.Observability;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Domain.Constants;
using Microsoft.AspNetCore.Http.Json;
using System.Net.Http.Json;
using DeclarationImportationService.API.Pdf;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSingleton<DeclarationPdfDocument>();
Debug.WriteLine("Starting configuration...");
Console.WriteLine("Starting configuration...");

builder.Services.AddAutoMapper(_ => { }, typeof(MappingProfile).Assembly);

// CORS : * = accepter tout
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder => // RenommÃ¯Â¿Â½ 'builder' en 'policyBuilder' pour Ã¯Â¿Â½viter conflit
        {
            policyBuilder.WithOrigins("*")
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));
builder.AddGuotObservability();

// Configuration de MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
    cfg.RegisterServicesFromAssembly(typeof(DeclarationImportationService.Application.ApplicationDependencyInjection).Assembly);
});
Debug.WriteLine("MediatR configured.");
Console.WriteLine("MediatR configured.");

builder.Services.AddApplication();
Debug.WriteLine("Application services added.");
Console.WriteLine("Application services added.");

Debug.WriteLine("Calling AddInfrastructure...");
Console.WriteLine("Calling AddInfrastructure...");
builder.Services.AddInfrastructure(builder.Configuration); 
Debug.WriteLine("Finished AddInfrastructure call.");
Console.WriteLine("Finished AddInfrastructure call.");

// Ajouter Health Checks
builder.Services.AddHealthChecks();
Debug.WriteLine("Health checks configured.");
Console.WriteLine("Health checks configured.");

// Ajouter Consul
builder.Services.AddConsulServices(builder.Configuration);
Debug.WriteLine("Consul services configured.");
Console.WriteLine("Consul services configured.");

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "API DÃƒÂ©claration d'importation",
        Version = "v1",
        Description = "API du microservice dÃƒÂ©claration d'importation : dossiers, commandes, lignes de commande et rÃƒÂ©fÃƒÂ©rentiels (pays, devises, modules, etc.)."
    });
    options.OperationFilter<SwaggerOperationDescriptionsFilter>();
});
Debug.WriteLine("Swagger configured.");
Console.WriteLine("Swagger configured.");

// JSON : convertisseur Guid tolÃƒÂ©rant (chaÃƒÂ®nes avec espaces, formats courants)
builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.Converters.Add(new FlexibleGuidConverter());
});

var app = builder.Build();
Debug.WriteLine("App built.");
Console.WriteLine("App built.");

// === Appliquer les migrations ici ===
Debug.WriteLine("Applying migrations...");
Console.WriteLine("Applying migrations...");
try
{
    // CrÃ¯Â¿Â½er une portÃ¯Â¿Â½e pour rÃ¯Â¿Â½soudre les services Scoped
    await using var scope = app.Services.CreateAsyncScope();
    var migrator = scope.ServiceProvider.GetRequiredService<IDatabaseMigrator>();
    await migrator.MigrateAsync();
    Debug.WriteLine("Migrations applied successfully.");
    Console.WriteLine("Migrations applied successfully.");
}
catch (Exception ex)
{
    Debug.WriteLine($"Failed to apply migrations: {ex.Message}");
    Console.WriteLine($"Failed to apply migrations: {ex.Message}");
    // DÃ¯Â¿Â½cider si l'application doit s'arrÃ¯Â¿Â½ter ou continuer
    if (!app.Environment.IsDevelopment())
        throw;
    // En Development : continuer pour permettre d'ouvrir Swagger (ex. SQL non dÃƒÂ©marrÃƒÂ©)
    Console.WriteLine("DÃƒÂ©marrage poursuivi sans migrations. VÃƒÂ©rifiez la connexion SQL (ex. Server=localhost,1420).");
}
// ===================================

// Configure the HTTP request pipeline Ã¢â‚¬â€ Swagger toujours disponible
app.UseGuotCorrelation();
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAllOrigins"); // Utiliser la politique CORS
app.MapDeclarationPdf();

// Enregistrer le service auprÃƒÂ¨s de Consul
app.UseConsulServiceDiscovery();
Debug.WriteLine("Consul service discovery configured.");
Console.WriteLine("Consul service discovery configured.");

// Health : exclure MassTransit (RabbitMQ peut ÃƒÂªtre lent au dÃƒÂ©marrage)
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => !string.Equals(check.Name, "masstransit-bus", StringComparison.OrdinalIgnoreCase)
}).AllowAnonymous();
Debug.WriteLine("Health check endpoint mapped.");
Console.WriteLine("Health check endpoint mapped.");

// ==================== MINIMAL APIs ====================

// ===== Endpoint Racine =====
app.MapGet("/", () => Results.Ok(new { message = "Le service dÃƒÂ©claration d'importation fonctionne", version = "v1.0.8", status = "OK" }))
    .WithName("ServiceStatus")
    .WithTags("Health")
    .AllowAnonymous();

// ===== API Commande =====
app.MapGet("/api/v1/commande", async (ICommandeService commandeService) =>
{
    try
    {
        var commandes = await commandeService.GetAllCommandesAsync();
        return Results.Ok(commandes);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la rÃ¯Â¿Â½cupÃ¯Â¿Â½ration des commandes.");
    }
})
    .WithName("GetAllCommandes")
    .WithTags("Commande");

app.MapGet("/api/v1/commande/{id:guid}", async (Guid id, ICommandeService commandeService) =>
{
    try
    {
        var commande = await commandeService.GetCommandeByIdAsync(id);
        if (commande == null)
        {
            return Results.NotFound(new { message = $"Commande non trouvÃ¯Â¿Â½e avec l'ID : {id}" });
        }
        return Results.Ok(commande);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la rÃƒÂ©cupÃƒÂ©ration de la commande.");
    }
})
    .WithName("GetCommande")
    .WithTags("Commande");

app.MapPost("/api/v1/commande", async ([FromBody] CreateCommandeDto commandeDto, IMediator mediator, IMapper mapper) =>
{
    try
    {
        var command = mapper.Map<CreateCommandeCommand>(commandeDto);
        var commandeId = await mediator.Send(command);
        return Results.Created($"/api/v1/commande/{commandeId}", new { id = commandeId });
    }
    catch (DeclarationImportationService.Application.Common.Exceptions.ValidationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la crÃ¯Â¿Â½ation de la commande.");
    }
})
.WithName("CreateCommande")
    .WithTags("Commande");

app.MapPut("/api/v1/commande/{id:guid}", async (Guid id, [FromBody] CommandeDetailDto commandeDto, ICommandeService commandeService) =>
{
    try
    {
        if (id != commandeDto.ID)
        {
            return Results.BadRequest(new { message = "L'ID de la commande ne correspond pas." });
        }
        await commandeService.UpdateCommandeAsync(commandeDto);
        return Results.NoContent();
    }
    catch (NotFoundException ex)
    {
        return Results.NotFound(new { message = ex.Message });
    }
    catch (DeclarationImportationService.Application.Common.Exceptions.ValidationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la mise Ã¯Â¿Â½ jour de la commande.");
    }
})
    .WithName("UpdateCommande")
    .WithTags("Commande");

app.MapDelete("/api/v1/commande/{id:guid}", async (Guid id, ICommandeService commandeService) =>
{
    try
    {
        await commandeService.DeleteCommandeAsync(id);
        return Results.NoContent();
    }
    catch (NotFoundException ex)
    {
        return Results.NotFound(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la suppression de la commande.");
    }
})
    .WithName("DeleteCommande")
    .WithTags("Commande");

app.MapGet("/api/v1/commande/dossier/{dossierId:guid}", async (Guid dossierId, ICommandeService commandeService) =>
{
    try
    {
        var commande = await commandeService.GetCommandeByDossierAsync(dossierId);
        if (commande == null)
        {
            return Results.NotFound(new { message = $"Aucune commande trouvÃ¯Â¿Â½e pour le dossier : {dossierId}" });
        }
        return Results.Ok(commande);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la rÃ¯Â¿Â½cupÃ¯Â¿Â½ration de la commande.");
    }
})
    .WithName("GetCommandeByDossier")
    .WithTags("Commande");

// ===== API Dossier =====
app.MapGet("/api/v1/dossiers", async (IDossierService dossierService) =>
{
    var dossiers = await dossierService.GetAllDossiersAsync();
    return Results.Ok(dossiers);
})
    .WithName("GetAllDossiers")
    .WithTags("Dossiers");

app.MapGet("/api/v1/dossiers/dgddci", async (
    DossierDbContext db,
    ICurrentUserService currentUser,
    HttpContext httpContext,
    string? search,
    string? importateur,
    string? etat,
    string? departement,
    string? noFacture,
    string? noDossier,
    string? niu,
    int? page,
    int? pageSize,
    CancellationToken cancellationToken) =>
{
    var organisation = NormalizeCode(currentUser.OrganisationCode);
    if (string.IsNullOrWhiteSpace(organisation))
    {
        return Results.BadRequest(new { message = "Le code SEG de l'organisation connectee est obligatoire." });
    }

    var departements = GetRequestedDepartements(httpContext);
    var query = db.Sets.VisaDossiers
        .AsNoTracking()
        .Include(visa => visa.Dossier)
        .Where(visa =>
            visa.Dossier != null &&
            visa.Dossier.Etat != DossierEtatCodes.BrouillonLegacy &&
            visa.Dossier.Etat != DossierEtatCodes.EnCoursAmendementLegacy);

    if (organisation == "SEG0004552")
    {
        query = query.Where(visa =>
            visa.Dossier != null &&
            visa.Dossier.Regime == "DI" &&
            visa.Organisation != null &&
            visa.Organisation.Trim().ToUpper() == "SEG0004552");

        if (departements.Count > 0)
        {
            query = query.Where(visa =>
                visa.Dossier != null &&
                departements.Contains((visa.Dossier.Departement ?? string.Empty).Trim().ToUpper()));
        }
    }
    else if (organisation == "SEG0004551")
    {
        query = query.Where(visa =>
            visa.Dossier != null &&
            visa.Organisation != null &&
            (
                (visa.Dossier.Regime == "ASI" && visa.Organisation.Trim().ToUpper() == "SEG0004551") ||
                (visa.Dossier.Regime == "DI" && visa.Organisation.Trim().ToUpper() == "SEG0004552")
            ));
    }
    else if (organisation == "SEG0004553")
    {
        query = query.Where(visa =>
            visa.Dossier != null &&
            visa.Dossier.Regime == "ASI" &&
            visa.Organisation != null &&
            visa.Organisation.Trim().ToUpper() == "SEG0004553");
    }
    else if (organisation == "SEG0004588")
    {
        query = query.Where(visa =>
            visa.Dossier != null &&
            visa.Organisation != null &&
            visa.Organisation.Trim().ToUpper() == "SEG0004588");
    }
    else
    {
        return Results.Ok(new PagedResult<DeclarationVisaListItem>(
            Array.Empty<DeclarationVisaListItem>(),
            page.GetValueOrDefault(1),
            pageSize.GetValueOrDefault(10),
            0,
            0));
    }

    if (!string.IsNullOrWhiteSpace(etat) &&
        !string.Equals(etat, "all", StringComparison.OrdinalIgnoreCase))
    {
        if (int.TryParse(etat, out var requestedEtat))
        {
            query = query.Where(visa => visa.Dossier != null && visa.Dossier.Etat == requestedEtat);
        }
    }

    if (!string.IsNullOrWhiteSpace(departement))
    {
        var term = departement.Trim().ToUpperInvariant();
        query = query.Where(visa =>
            visa.Dossier != null &&
            ((visa.Dossier.Departement ?? string.Empty).Trim().ToUpper()).Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(visa =>
            visa.Dossier != null &&
            (
                (visa.Dossier.NoDossier ?? string.Empty).Contains(term) ||
                (visa.Dossier.ImportateurNIU ?? string.Empty).Contains(term) ||
                (visa.Dossier.ImportateurNom ?? string.Empty).Contains(term) ||
                (visa.Dossier.ExportateurNom ?? string.Empty).Contains(term) ||
                (visa.Dossier.Departement ?? string.Empty).Contains(term) ||
                visa.Dossier.Commandes.Any(commande =>
                    (commande.NoFacture ?? string.Empty).Contains(term) ||
                    (commande.Intitule ?? string.Empty).Contains(term))
            ));
    }

    if (!string.IsNullOrWhiteSpace(importateur))
    {
        var term = importateur.Trim();
        query = query.Where(visa =>
            visa.Dossier != null &&
            (visa.Dossier.ImportateurNom ?? string.Empty).Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(noFacture))
    {
        var term = noFacture.Trim();
        query = query.Where(visa =>
            visa.Dossier != null &&
            visa.Dossier.Commandes.Any(commande => (commande.NoFacture ?? string.Empty).Contains(term)));
    }

    if (!string.IsNullOrWhiteSpace(noDossier))
    {
        var term = noDossier.Trim();
        query = query.Where(visa =>
            visa.Dossier != null &&
            (visa.Dossier.NoDossier ?? string.Empty).Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(niu))
    {
        var term = niu.Trim();
        query = query.Where(visa =>
            visa.Dossier != null &&
            (visa.Dossier.ImportateurNIU ?? string.Empty).Contains(term));
    }

    var currentPage = Math.Max(1, page.GetValueOrDefault(1));
    var currentPageSize = Math.Clamp(pageSize.GetValueOrDefault(10), 1, 100);
    var totalItems = await query.CountAsync(cancellationToken);
    var totalPages = totalItems == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)currentPageSize);

    var dossiers = await query
        .OrderByDescending(visa => visa.Dossier!.CreerLe)
        .Skip((currentPage - 1) * currentPageSize)
        .Take(currentPageSize)
        .Select(visa => new DeclarationVisaListItem(
            visa.Dossier!.ID,
            visa.Dossier.NoDossier,
            visa.Dossier.Etat,
            visa.Dossier.Regime,
            visa.Dossier.Departement,
            visa.Dossier.Transitaire,
            visa.Dossier.ImportateurNom,
            visa.Dossier.ImportateurNIU,
            visa.Dossier.ExportateurNom,
            visa.Dossier.ModeDeTransport,
            visa.Dossier.Commandes
                .OrderBy(commande => commande.CreerLe)
                .Select(commande => commande.NoFacture)
                .FirstOrDefault(),
            visa.Dossier.Commandes
                .OrderBy(commande => commande.CreerLe)
                .Select(commande => commande.Intitule)
                .FirstOrDefault(),
            visa.ID,
            visa.Partenaire,
            visa.Organisation,
            visa.VisaOK,
            !visa.VisaOK,
            visa.Timestamp,
            visa.Dossier.CreerLe))
        .ToListAsync(cancellationToken);

    return Results.Ok(new PagedResult<DeclarationVisaListItem>(
        dossiers,
        currentPage,
        currentPageSize,
        totalItems,
        totalPages));
})
    .WithName("GetDgDdciDossiers")
    .WithTags("Dossiers");

app.MapGet("/api/v1/dossiers/signataire/{id:guid}", async (
    Guid id,
    DossierDbContext db,
    ICurrentUserService currentUser,
    IMapper mapper,
    CancellationToken cancellationToken) =>
{
    var organisation = NormalizeCode(currentUser.OrganisationCode);
    if (string.IsNullOrWhiteSpace(organisation))
    {
        return Results.BadRequest(new { message = "Le code SEG de l'organisation signataire est obligatoire." });
    }

    var dossier = await db.Sets.Dossiers
        .AsNoTracking()
        .Include(item => item.Commandes)
            .ThenInclude(item => item.LignesCommandes)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Maritime)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Aerien)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Routier)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Fluvial)
        .Include(item => item.VisaDossiers)
        .FirstOrDefaultAsync(item => item.ID == id, cancellationToken);

    if (dossier is null)
    {
        return Results.NotFound(new { message = $"Dossier introuvable avec l'ID : {id}" });
    }

    var visible = dossier.Etat != DossierEtatCodes.BrouillonLegacy &&
        dossier.Etat != DossierEtatCodes.EnCoursAmendementLegacy &&
        dossier.VisaDossiers.Any(visa =>
            IsVisaVisibleForOrganisation(visa.Organisation, organisation, dossier.Regime));

    if (!visible)
    {
        return Results.NotFound(new { message = $"Dossier non visible avec l'ID : {id}" });
    }

    var dto = mapper.Map<DossierDto>(dossier);
    dto.Commandes = mapper.Map<ICollection<CommandeDetailDto>>(dossier.Commandes);
    return Results.Ok(dto);
})
    .WithName("GetDossierSignataire")
    .WithTags("Dossiers");

app.MapPost("/api/v1/dossiers", async ([FromBody] CreateDossierDto dossierDto, IDossierService dossierService) =>
{
    try
    {
        var createdDossier = await dossierService.CreateDossierAsync(dossierDto);
        DeclarationTelemetry.SetDossier(createdDossier.ID);
        DeclarationTelemetry.RecordDossierOperation("created");
        return Results.Created($"/api/v1/dossiers/{createdDossier.ID}", createdDossier);
    }
    catch (ArgumentException ex)
    {
        DeclarationTelemetry.RecordDossierFailure("create", ex);
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        DeclarationTelemetry.RecordDossierFailure("create", ex);
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Erreur lors de la création du dossier.");
    }
})
    .WithName("CreateDossier")
    .WithTags("Dossiers");

app.MapGet("/api/v1/dossiers/{id:guid}", async (Guid id, IDossierService dossierService) =>
{
    try
    {
        var dossier = await dossierService.GetDossierByIdAsync(id);
        return Results.Ok(dossier);
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
})
    .WithName("GetDossier")
    .WithTags("Dossiers");

app.MapGet("/api/v1/public/declarations/{id:guid}/verification", async (
    Guid id,
    DossierDbContext db,
    CancellationToken cancellationToken) =>
{
    var dossier = await db.Sets.Dossiers
        .AsNoTracking()
        .Where(item => item.ID == id && item.Etat == DossierEtatCodes.SigneLegacy)
        .Select(item => new
        {
            item.ID,
            item.NoDossier,
            item.Regime,
            item.DateDebut,
            item.DateFin,
            Etat = item.Etat,
            Validations = item.VisaDossiers
                .Where(visa => visa.VisaOK)
                .OrderBy(visa => visa.Partenaire)
                .ThenBy(visa => visa.Organisation)
                .Select(visa => new
                {
                    visa.Partenaire,
                    visa.Organisation,
                    DateValidation = visa.Timestamp,
                    SignePar = visa.ModifierPar
                })
                .ToList()
        })
        .FirstOrDefaultAsync(cancellationToken);

    return dossier is null
        ? Results.NotFound(new { message = "Declaration validee introuvable." })
        : Results.Ok(dossier);
})
    .WithName("VerifyPublicDeclaration")
    .WithTags("Dossiers")
    .AllowAnonymous();

app.MapGet("/api/v1/dossiers/numero/{noDossier}", async (string noDossier, IDossierService dossierService) =>
{
    var dossier = await dossierService.GetDossierByNumeroAsync(noDossier);
    if (dossier == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(dossier);
})
    .WithName("GetDossierByNumero")
    .WithTags("Dossiers");

app.MapPut("/api/v1/dossiers/{id:guid}", async (Guid id, [FromBody] DossierDto dossierDto, IDossierService dossierService) =>
{
    if (id != dossierDto.ID)
    {
        return Results.BadRequest();
    }
    await dossierService.UpdateDossierAsync(dossierDto);
    return Results.NoContent();
})
    .WithName("UpdateDossier")
    .WithTags("Dossiers");

app.MapDelete("/api/v1/dossiers/{id:guid}", (Guid id, HttpContext httpContext) =>
{
    if (!IsAdministrator(httpContext))
    {
        return Results.Forbid();
    }

    return Results.Conflict(new
    {
        message = $"Utilisez /api/v1/admin/dossiers/{id}/complete afin de verifier que la Declaration n'est pas consommee."
    });
})
    .WithName("DeleteDossier")
    .WithTags("Dossiers");

app.MapDelete("/api/v1/admin/dossiers/{reference}/complete", async (
    string reference,
    HttpContext httpContext,
    DossierDbContext db,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    if (!IsAdministrator(httpContext))
    {
        return Results.Forbid();
    }

    var normalizedReference = reference.Trim();
    var dossier = Guid.TryParse(normalizedReference, out var dossierId)
        ? await db.Sets.Dossiers.AsNoTracking()
            .Where(item => item.ID == dossierId)
            .Select(item => new { item.ID, item.NoDossier })
            .FirstOrDefaultAsync(cancellationToken)
        : await db.Sets.Dossiers.AsNoTracking()
            .Where(item => item.NoDossier == normalizedReference)
            .Select(item => new { item.ID, item.NoDossier })
            .FirstOrDefaultAsync(cancellationToken);

    if (dossier is null)
    {
        return Results.NotFound(new { message = $"Declaration introuvable : {normalizedReference}" });
    }

    var assuranceBaseUrl = (configuration["AssuranceService:BaseUrl"]
        ?? "http://assuranceservice:8080/api/v1").TrimEnd('/');
    using var consumptionRequest = new HttpRequestMessage(
        HttpMethod.Get,
        $"{assuranceBaseUrl}/admin/declarations/{dossier.ID}/consumption");
    ForwardIdentityHeaders(httpContext, consumptionRequest);

    HttpResponseMessage consumptionResponse;
    try
    {
        consumptionResponse = await httpClientFactory.CreateClient()
            .SendAsync(consumptionRequest, cancellationToken);
    }
    catch (HttpRequestException)
    {
        return Results.Problem(
            statusCode: StatusCodes.Status503ServiceUnavailable,
            title: "Verification de l'Assurance impossible",
            detail: "La suppression est bloquee car le service Assurance est indisponible.");
    }

    using (consumptionResponse)
    {
        if (!consumptionResponse.IsSuccessStatusCode)
        {
            return Results.Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Verification de l'Assurance impossible",
                detail: $"La suppression est bloquee car le service Assurance a repondu {(int)consumptionResponse.StatusCode}.");
        }

        var consumption = await consumptionResponse.Content.ReadFromJsonAsync<DeclarationConsumptionResponse>(cancellationToken);
        if (consumption?.Consumed == true)
        {
            return Results.Conflict(new
            {
                message = "Suppression impossible : cette Declaration est deja consommee par une Assurance.",
                declaration = dossier.NoDossier,
                consumers = consumption.Assurances
            });
        }
    }

    Dictionary<string, int>? deletedTables = null;
    var strategy = db.Database.CreateExecutionStrategy();

    await strategy.ExecuteAsync(async () =>
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);
        var counts = new Dictionary<string, int>();
        var commandeIds = db.Sets.Commandes
            .Where(item => item.DossierId == dossier.ID)
            .Select(item => item.ID);
        var amendementIds = db.Sets.Amendements
            .Where(item => item.DossierId == dossier.ID)
            .Select(item => item.Id);

        counts["VisaAmendements"] = await db.Sets.VisaAmendements
            .Where(item => amendementIds.Contains(item.AmendementId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["HistoriqueAmendements"] = await db.Sets.HistoriqueAmendements
            .Where(item => amendementIds.Contains(item.AmendementId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["AncienDossiers"] = await db.Sets.AncienDossiers
            .Where(item => item.DossierId == dossier.ID || amendementIds.Contains(item.AmendementId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["Amendements"] = await db.Sets.Amendements
            .Where(item => item.DossierId == dossier.ID)
            .ExecuteDeleteAsync(cancellationToken);
        counts["Documents"] = await db.Sets.Documents
            .Where(item => item.DossierId == dossier.ID)
            .ExecuteDeleteAsync(cancellationToken);
        counts["VisaDossiers"] = await db.Sets.VisaDossiers
            .Where(item => item.DossierId == dossier.ID)
            .ExecuteDeleteAsync(cancellationToken);
        counts["Maritimes"] = await db.Sets.Maritimes
            .Where(item => commandeIds.Contains(item.CommandeId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["Aeriens"] = await db.Sets.Aeriens
            .Where(item => commandeIds.Contains(item.CommandeId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["Routiers"] = await db.Sets.Routiers
            .Where(item => commandeIds.Contains(item.CommandeId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["Fluvials"] = await db.Sets.Fluvials
            .Where(item => commandeIds.Contains(item.CommandeId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["LignesCommandes"] = await db.Sets.LignesCommandes
            .Where(item => commandeIds.Contains(item.CommandeId))
            .ExecuteDeleteAsync(cancellationToken);
        counts["Commandes"] = await db.Sets.Commandes
            .Where(item => item.DossierId == dossier.ID)
            .ExecuteDeleteAsync(cancellationToken);
        counts["Dossiers"] = await db.Sets.Dossiers
            .Where(item => item.ID == dossier.ID)
            .ExecuteDeleteAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
        deletedTables = counts;
    });

    return Results.Ok(new
    {
        message = "Declaration complete supprimee.",
        id = dossier.ID,
        numero = dossier.NoDossier,
        tables = deletedTables
    });
})
    .WithName("AdminDeleteCompleteDeclaration")
    .WithTags("Administration");

app.MapPost("/api/v1/dossiers/{id:guid}/soumettre", async (Guid id, IMediator mediator) =>
{
    try
    {
        var command = new SubmitDossierCommand(id);
        var numero = await mediator.Send(command);
        DeclarationTelemetry.SetDossier(id);
        DeclarationTelemetry.RecordDossierOperation("submitted");
        return Results.Ok(new { numero, message = "Dossier soumis avec succÃƒÂ¨s" });
    }
    catch (InvalidOperationException ex)
    {
        DeclarationTelemetry.RecordDossierFailure("submit", ex);
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        DeclarationTelemetry.RecordDossierFailure("submit", ex);
        return Results.Problem(detail: ex.Message, statusCode: 500);
    }
})
    .WithName("SoumettreDossier")
    .WithTags("Dossiers");

app.MapPost("/api/v1/dossiers/{id:guid}/amendements", async (
    Guid id,
    [FromBody] CreateAmendementRequest request,
    DossierDbContext db,
    ICurrentUserService currentUser,
    CancellationToken cancellationToken) =>
{
    var dossier = await db.Sets.Dossiers
        .Include(item => item.Commandes)
            .ThenInclude(item => item.LignesCommandes)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Maritime)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Aerien)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Routier)
        .Include(item => item.Commandes)
            .ThenInclude(item => item.Fluvial)
        .Include(item => item.VisaDossiers)
        .AsSplitQuery()
        .FirstOrDefaultAsync(item => item.ID == id, cancellationToken);

    if (dossier is null)
    {
        return Results.NotFound(new { message = $"Dossier introuvable avec l'ID : {id}" });
    }

    if (dossier.Etat != DossierEtatCodes.SigneLegacy)
    {
        return Results.BadRequest(new { message = "Un amendement ne peut etre cree que sur une declaration ouverte (etat 50)." });
    }

    var organisation = NormalizeCode(currentUser.OrganisationCode);
    if (!string.IsNullOrWhiteSpace(organisation))
    {
        var isCreator = string.Equals(NormalizeCode(dossier.OCRE), organisation, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(NormalizeCode(dossier.Transitaire), organisation, StringComparison.OrdinalIgnoreCase);

        if (!isCreator)
        {
            return Results.BadRequest(new { message = "Seul l'importateur ou le transitaire du dossier peut creer un amendement." });
        }
    }

    var hasActiveAmendement = await db.Sets.Amendements.AnyAsync(item =>
        item.DossierId == id &&
        item.Etat != 40 &&
        item.Etat != DossierEtatCodes.RefuseSecondaireLegacy &&
        item.Etat != DossierEtatCodes.RefuseLegacy,
        cancellationToken);

    if (hasActiveAmendement)
    {
        return Results.BadRequest(new { message = "Ce dossier possede deja un amendement actif." });
    }

    if (string.IsNullOrWhiteSpace(request.TypeAmendement))
    {
        return Results.BadRequest(new { message = "Le type d'amendement est obligatoire." });
    }

    var typeAmendement = request.TypeAmendement.Trim().ToUpperInvariant();
    if (typeAmendement is not ("MODIFICATION" or "PROROGATION" or "ANNULATION"))
    {
        return Results.BadRequest(new { message = "Type d'amendement invalide. Valeurs attendues : MODIFICATION, PROROGATION ou ANNULATION." });
    }
    var motif = request.Motif?.Trim();
    if (string.IsNullOrWhiteSpace(motif))
    {
        return Results.BadRequest(new { message = "Le motif est obligatoire." });
    }

    if (typeAmendement == "PROROGATION" && (!request.Prorogation.HasValue || request.Prorogation.Value <= 0))
    {
        return Results.BadRequest(new { message = "Le nombre de mois est obligatoire pour une prorogation." });
    }
    var snapshotOptions = new System.Text.Json.JsonSerializerOptions
    {
        ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles,
        WriteIndented = false
    };
    var snapshotJson = System.Text.Json.JsonSerializer.Serialize(dossier, snapshotOptions);
    var now = DateTime.UtcNow;
    var user = string.IsNullOrWhiteSpace(currentUser.UserName) ? "System" : currentUser.UserName;

    var amendement = new Amendement
    {
        DossierId = dossier.ID,
        NumeroAmendement = GenerateAmendementNumber(dossier.NoDossier),
        TypeAmendement = typeAmendement,
        Etat = DossierEtatCodes.BrouillonLegacy,
        Motif = motif,
        Observation = null,
        Prorogation = typeAmendement == "PROROGATION" ? request.Prorogation : null,
        DateDemande = now,
        CreerLe = now,
        CreerPar = user
    };

    db.Sets.Amendements.Add(amendement);
    db.Sets.AncienDossiers.Add(new AncienDossier
    {
        Amendement = amendement,
        DossierId = dossier.ID,
        NoDossier = dossier.NoDossier,
        SnapshotVersion = 1,
        SnapshotJson = snapshotJson,
        CreerLe = now,
        CreerPar = user
    });
    db.Sets.HistoriqueAmendements.Add(new HistoriqueAmendement
    {
        Amendement = amendement,
        Action = "CREATION",
        Auteur = user,
        DateAction = now,
        NouvelleValeur = "Creation amendement et snapshot de la declaration source.",
        CreerLe = now,
        CreerPar = user
    });

    dossier.Etat = DossierEtatCodes.EnCoursAmendementLegacy;
    dossier.ModifierLe = now;
    dossier.ModifierPar = user;

    await db.SaveChangesAsync(cancellationToken);

    return Results.Created($"/api/v1/amendements/{amendement.Id}", new
    {
        amendement.Id,
        amendement.NumeroAmendement,
        amendement.DossierId,
        amendement.Etat,
        DossierEtat = dossier.Etat,
        message = "Amendement cree. La declaration officielle est verrouillee jusqu'a validation ou refus de l'amendement."
    });
})
    .WithName("CreateDossierAmendement")
    .WithTags("Amendements");

app.MapGet("/api/v1/dossiers/{id:guid}/amendements", async (Guid id, DossierDbContext db, CancellationToken cancellationToken) =>
{
    var amendements = await db.Sets.Amendements
        .AsNoTracking()
        .Where(item => item.DossierId == id)
        .OrderByDescending(item => item.DateDemande)
        .Select(item => new AmendementListItem(
            item.Id,
            item.DossierId,
            item.NumeroAmendement,
            item.TypeAmendement,
            item.Etat,
            item.Motif,
            item.Prorogation,
            item.DateDemande,
            item.DateValidation,
            item.CreerPar))
        .ToListAsync(cancellationToken);

    return Results.Ok(amendements);
})
    .WithName("GetDossierAmendements")
    .WithTags("Amendements");

app.MapGet("/api/v1/amendements/{id:guid}", async (Guid id, DossierDbContext db, CancellationToken cancellationToken) =>
{
    var amendement = await db.Sets.Amendements
        .AsNoTracking()
        .Include(item => item.AncienDossier)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.LignesCommandes)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Maritime)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Aerien)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Routier)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Fluvial)
        .Include(item => item.Historiques)
        .Include(item => item.VisaAmendements)
        .AsSplitQuery()
        .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    if (amendement is null)
    {
        return Results.NotFound(new { message = $"Amendement introuvable avec l'ID : {id}" });
    }

    var computedHistories = amendement.Dossier is null
        ? new List<HistoriqueAmendement>()
        : BuildAmendementModificationHistory(amendement, amendement.Dossier, amendement.CreerPar ?? "System", DateTime.UtcNow);
    var relevantStoredHistories = amendement.Historiques
        .Where(item => !string.Equals(item.Action, "MODIFICATION", StringComparison.OrdinalIgnoreCase) ||
            ContainsHistory(computedHistories, item));
    var displayHistories = MergeAmendementHistories(relevantStoredHistories, computedHistories);

    return Results.Ok(new
    {
        amendement.Id,
        amendement.DossierId,
        amendement.NumeroAmendement,
        amendement.TypeAmendement,
        amendement.Etat,
        amendement.Motif,
        amendement.Observation,
        amendement.Prorogation,
        amendement.DateDemande,
        amendement.DateValidation,
        AncienDossier = amendement.AncienDossier is null ? null : new
        {
            amendement.AncienDossier.Id,
            amendement.AncienDossier.NoDossier,
            amendement.AncienDossier.SnapshotVersion,
            amendement.AncienDossier.SnapshotJson
        },
        Historiques = displayHistories
            .Where(item => item.Action != "MODIFICATION" || !HistoryValuesEqual(item.AncienneValeur, item.NouvelleValeur))
            .OrderBy(item => item.DateAction)
            .Select(item => new
            {
                item.Id,
                item.AmendementId,
                item.Action,
                item.Champ,
                item.AncienneValeur,
                item.NouvelleValeur,
                item.Auteur,
                item.DateAction,
                item.CreerLe,
                item.ModifierLe,
                item.CreerPar,
                item.ModifierPar
            }),
        Visas = amendement.VisaAmendements
            .OrderBy(item => item.Organisation)
            .Select(item => new
            {
                item.Id,
                item.AmendementId,
                item.Partenaire,
                item.Organisation,
                item.VisaOK,
                item.Message,
                item.Licence,
                item.Timestamp,
                item.VisaContenue,
                item.CreerLe,
                item.ModifierLe,
                item.CreerPar,
                item.ModifierPar
            })
    });
})
    .WithName("GetAmendement")
    .WithTags("Amendements");

app.MapPost("/api/v1/amendements/{id:guid}/historique/synchroniser", async (
    Guid id,
    DossierDbContext db,
    ICurrentUserService currentUser,
    CancellationToken cancellationToken) =>
{
    var amendement = await db.Sets.Amendements
        .Include(item => item.AncienDossier)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.LignesCommandes)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Maritime)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Aerien)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Routier)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Fluvial)
        .AsSplitQuery()
        .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    if (amendement is null || amendement.Dossier is null || amendement.AncienDossier is null)
    {
        return Results.NotFound(new { message = $"Amendement introuvable avec l'ID : {id}" });
    }

    var now = DateTime.UtcNow;
    var user = string.IsNullOrWhiteSpace(currentUser.UserName) ? "System" : currentUser.UserName;
    var histories = BuildAmendementModificationHistory(amendement, amendement.Dossier, user, now);

    var existing = await db.Sets.HistoriqueAmendements
        .Where(item => item.AmendementId == id && item.Action == "MODIFICATION")
        .ToListAsync(cancellationToken);
    var stale = existing
        .Where(item => !ContainsHistory(histories, item))
        .ToList();
    var missing = histories
        .Where(item => !ContainsHistory(existing, item))
        .ToList();

    db.Sets.HistoriqueAmendements.RemoveRange(stale);
    db.Sets.HistoriqueAmendements.AddRange(missing);
    await db.SaveChangesAsync(cancellationToken);

    return Results.Ok(new { amendement.Id, Count = missing.Count, Removed = stale.Count, message = "Historique amendement synchronise." });
})
    .WithName("SyncAmendementHistorique")
    .WithTags("Amendements");
app.MapPost("/api/v1/amendements/{id:guid}/soumettre", async (
    Guid id,
    DossierDbContext db,
    ICurrentUserService currentUser,
    CancellationToken cancellationToken) =>
{
    var amendement = await db.Sets.Amendements
        .Include(item => item.AncienDossier)
        .Include(item => item.Historiques)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.LignesCommandes)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Maritime)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Aerien)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Routier)
        .Include(item => item.Dossier)
            .ThenInclude(item => item!.Commandes)
                .ThenInclude(item => item.Fluvial)
        .AsSplitQuery()
        .FirstOrDefaultAsync(item => item.Id == id, cancellationToken);

    if (amendement is null || amendement.Dossier is null)
    {
        return Results.NotFound(new { message = $"Amendement introuvable avec l'ID : {id}" });
    }

    if (amendement.Etat != DossierEtatCodes.BrouillonLegacy && amendement.Etat != DossierEtatCodes.ModificationDemandeeLegacy)
    {
        return Results.BadRequest(new { message = "Seul un amendement elabore ou retourne en modification peut etre soumis." });
    }

    var now = DateTime.UtcNow;
    var user = string.IsNullOrWhiteSpace(currentUser.UserName) ? "System" : currentUser.UserName;
    var currentModificationHistories = BuildAmendementModificationHistory(amendement, amendement.Dossier, user, now);
    var storedModificationHistories = amendement.Historiques
        .Where(item => string.Equals(item.Action, "MODIFICATION", StringComparison.OrdinalIgnoreCase))
        .ToList();
    var staleModificationHistories = storedModificationHistories
        .Where(item => !ContainsHistory(currentModificationHistories, item))
        .ToList();
    var modificationHistories = currentModificationHistories
        .Where(item => !ContainsHistory(storedModificationHistories, item))
        .ToList();
    db.Sets.HistoriqueAmendements.RemoveRange(staleModificationHistories);
    db.Sets.HistoriqueAmendements.AddRange(modificationHistories);

    amendement.Etat = amendement.Etat == DossierEtatCodes.ModificationDemandeeLegacy
        ? DossierEtatCodes.ModificationSoumiseLegacy
        : DossierEtatCodes.SoumisLegacy;
    amendement.ModifierLe = now;
    amendement.ModifierPar = user;

    db.Sets.HistoriqueAmendements.Add(new HistoriqueAmendement
    {
        AmendementId = amendement.Id,
        Action = "SOUMISSION",
        Auteur = user,
        DateAction = now,
        NouvelleValeur = $"Amendement soumis au circuit de signature. Etat {amendement.Etat}.",
        CreerLe = now,
        CreerPar = user
    });

    await db.SaveChangesAsync(cancellationToken);
    return Results.Ok(new { amendement.Id, amendement.Etat, message = "Amendement soumis." });
})
    .WithName("SubmitAmendement")
    .WithTags("Amendements");
app.MapGet("/api/v1/dossiers/{id:guid}/visas", async (Guid id, DossierDbContext db, CancellationToken cancellationToken) =>
{
    var visas = await db.Sets.VisaDossiers
        .AsNoTracking()
        .Where(visa => visa.DossierId == id)
        .OrderBy(visa => visa.Partenaire)
        .ThenBy(visa => visa.Organisation)
        .Select(visa => new
        {
            visa.ID,
            visa.DossierId,
            visa.Partenaire,
            visa.Organisation,
            visa.VisaOK,
            visa.Message,
            visa.Licence,
            visa.Timestamp,
            visa.VisaContenue,
            visa.CreerLe,
            visa.ModifierLe,
            visa.CreerPar,
            visa.ModifierPar
        })
        .ToListAsync(cancellationToken);

    return Results.Ok(visas);
})
    .WithName("GetDossierVisas")
    .WithTags("Dossiers");

app.MapPost("/api/v1/dossiers/{id:guid}/signer", async (
    Guid id,
    [FromBody] SignerDossierRequest request,
    DossierDbContext db,
    ICurrentUserService currentUser,
    CancellationToken cancellationToken) =>
{
    var organisation = NormalizeCode(currentUser.OrganisationCode);
    if (string.IsNullOrWhiteSpace(organisation))
    {
        organisation = NormalizeCode(request.Organisation);
    }

    if (string.IsNullOrWhiteSpace(organisation))
    {
        return Results.BadRequest(new { message = "Le code SEG de l'organisation signataire est obligatoire." });
    }

    var visa = await db.Sets.VisaDossiers
        .Include(item => item.Dossier)
        .FirstOrDefaultAsync(item =>
            item.DossierId == id &&
            item.Organisation != null &&
            (
                item.Organisation.Trim().ToUpper() == organisation ||
                (
                    organisation == "SEG0004551" &&
                    item.Organisation.Trim().ToUpper() == "SEG0004552" &&
                    item.Dossier != null &&
                    item.Dossier.Regime == "DI"
                )
            ),
            cancellationToken);

    if (visa is null || visa.Dossier is null)
    {
        return Results.NotFound(new { message = "Aucun visa a signer trouve pour cette organisation." });
    }

    if (visa.Dossier.Etat != DossierEtatCodes.SoumisLegacy && visa.Dossier.Etat != DossierEtatCodes.ModificationSoumiseLegacy)
    {
        return Results.BadRequest(new { message = "Seuls les dossiers en visa demande ou modification soumise peuvent etre signes." });
    }

    var decision = NormalizeCode(request.Decision);
    if (decision == DossierEtatCodes.ModificationDemandee || decision == "14" || decision == "MODIFICATION_DEMANDEE")
    {
        var now = DateTime.UtcNow;
        visa.VisaOK = false;
        visa.Message = string.IsNullOrWhiteSpace(request.Message)
            ? "Modification demandee."
            : request.Message;
        visa.Timestamp = now;
        visa.ModifierLe = now;
        visa.ModifierPar = currentUser.UserName;
        visa.Dossier.Etat = DossierEtatCodes.ModificationDemandeeLegacy;

        await db.SaveChangesAsync(cancellationToken);

        DeclarationTelemetry.SetDossier(id);
        DeclarationTelemetry.RecordDossierOperation("modification_requested");

        return Results.Ok(new
        {
            message = "Modification demandee. Le dossier est retourne au declarant.",
            dossierOuvert = false
        });
    }

    if (!string.IsNullOrWhiteSpace(decision) && decision != "13" && decision != "VALIDER")
    {
        return Results.BadRequest(new { message = "Decision invalide. Valeurs acceptees : 13/VALIDER ou 14/MODIFICATION_DEMANDEE." });
    }

    if (!visa.VisaOK)
    {
        var now = DateTime.UtcNow;
        visa.VisaOK = true;
        visa.Timestamp = now;
        visa.Message = request.Message;
        visa.Licence = request.Licence;
        visa.VisaContenue = request.VisaContenue;
        visa.ModifierLe = now;
        visa.ModifierPar = currentUser.UserName;

        if (IsDeclarationDateAuthority(visa.Partenaire, visa.Organisation))
        {
            visa.Dossier.DateDebut = now;
            visa.Dossier.DateFin = CalculateDeclarationDateFin(now, visa.Dossier.Regime);
        }
    }

    var allVisas = await db.Sets.VisaDossiers
        .Where(item => item.DossierId == id)
        .ToListAsync(cancellationToken);

    var dossierOuvert = allVisas.Count > 0 && allVisas.All(item => item.VisaOK || item.ID == visa.ID);
    if (dossierOuvert)
    {
        visa.Dossier.Etat = DossierEtatCodes.SigneLegacy;
    }

    await db.SaveChangesAsync(cancellationToken);

    DeclarationTelemetry.SetDossier(id);
    DeclarationTelemetry.RecordDossierOperation(dossierOuvert ? "opened" : "visa_signed");

    return Results.Ok(new
    {
        message = dossierOuvert
            ? "Signature enregistree. Tous les visas sont valides, le dossier est ouvert."
            : "Signature enregistree.",
        dossierOuvert
    });
})
    .WithName("SignerDossier")
    .WithTags("Dossiers");

app.MapGet("/api/v1/dossiers/liste", async (IDossierService dossierService) =>
{
    var dossiers = await dossierService.GetAllDossiersAsync();
    var liste = dossiers.Select(d => new { d.ID, d.NoDossier });
    return Results.Ok(liste);
})
    .WithName("GetDossiersList")
    .WithTags("Dossiers");

// ===== API Ligne Commande =====
app.MapGet("/api/v1/lignecommande", async (ILigneService ligneService) =>
{
    var lignes = await ligneService.GetAllLigneCommandesAsync();
    return Results.Ok(lignes);
})
    .WithName("GetAllLigneCommandes")
    .WithTags("Ligne Commande");

app.MapPost("/api/v1/lignecommande", async ([FromBody] CreateLignesCommandeDto ligneDto, ILigneService ligneService) =>
{
    try
    {
        var createdLigne = await ligneService.CreateLigneCommandeAsync(ligneDto);
        return Results.Created($"/api/v1/lignecommande/{createdLigne.ID}", createdLigne);
    }
    catch (ValidationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (NotFoundException ex)
    {
        return Results.NotFound(new { message = ex.Message });
    }
})
    .WithName("CreateLigneCommande")
    .WithTags("Ligne Commande");

app.MapGet("/api/v1/lignecommande/{id:guid}", async (Guid id, ILigneService ligneService) =>
{
    var ligne = await ligneService.GetLigneCommandeByIdAsync(id);
    if (ligne == null)
    {
        return Results.NotFound();
    }
    return Results.Ok(ligne);
})
    .WithName("GetLigneCommande")
    .WithTags("Ligne Commande");

app.MapPut("/api/v1/lignecommande/{id:guid}", async (Guid id, [FromBody] LignesCommandeDto ligneDto, ILigneService ligneService) =>
{
    Console.WriteLine($"PUT /api/v1/lignecommande/{id} - Body ID: {ligneDto.ID}");
    if (id != ligneDto.ID)
    {
        return Results.BadRequest();
    }
    try
    {
        await ligneService.UpdateLigneCommandeAsync(ligneDto);
        return Results.NoContent();
    }
    catch (ValidationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (NotFoundException ex)
    {
        return Results.NotFound(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erreur UpdateLigneCommande {id}: {ex}");
        return Results.Problem(detail: ex.Message, statusCode: 500);
    }
})
    .WithName("UpdateLigneCommande")
    .WithTags("Ligne Commande");

app.MapDelete("/api/v1/lignecommande/{id:guid}", async (Guid id, ILigneService ligneService) =>
{
    await ligneService.DeleteLigneCommandeAsync(id);
    return Results.NoContent();
})
    .WithName("DeleteLigneCommande")
    .WithTags("Ligne Commande");

// ===== API Documents =====
app.MapPost("/api/v1/dossiers/{dossierId:guid}/documents", async (
    Guid dossierId,
    HttpContext httpContext,
    DossierDbContext db,
    IDocumentRepository documentRepository,
    IObjectStorageService storage,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    var dossierExists = await db.Sets.Dossiers.AnyAsync(d => d.ID == dossierId, cancellationToken);
    if (!dossierExists)
        return Results.NotFound(new { message = $"Dossier non trouvÃƒÂ© avec l'ID : {dossierId}" });

    var form = await httpContext.Request.ReadFormAsync(cancellationToken);
    var file = form.Files.FirstOrDefault();
    if (file == null || file.Length == 0)
        return Results.BadRequest(new { message = "Aucun fichier fourni." });

    const long maxDocumentSizeBytes = 4 * 1024 * 1024;
    if (file.Length > maxDocumentSizeBytes)
        return Results.BadRequest(new { message = "Fichier trop volumineux. Taille maximale autorisee : 4 Mo." });

    var allowedExtensions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        ".pdf",
        ".jpeg",
        ".jpg",
        ".png"
    };
    var allowedContentTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "application/pdf",
        "image/jpeg",
        "image/png"
    };
    var extension = Path.GetExtension(file.FileName);
    if (string.IsNullOrWhiteSpace(extension) || !allowedExtensions.Contains(extension))
        return Results.BadRequest(new { message = "Extension de fichier non autorisee. Formats acceptes : pdf, jpeg, jpg, png." });

    if (!string.IsNullOrWhiteSpace(file.ContentType) && !allowedContentTypes.Contains(file.ContentType))
        return Results.BadRequest(new { message = "Type de fichier non autorise. Formats acceptes : pdf, jpeg, jpg, png." });

    var rawDate = form["date"].FirstOrDefault();
    if (string.IsNullOrWhiteSpace(rawDate))
        return Results.BadRequest(new { message = "La date du document est obligatoire." });
    if (!DateTimeOffset.TryParse(rawDate, out var parsedDate))
        return Results.BadRequest(new { message = "La date du document est invalide." });
    var documentDate = parsedDate.UtcDateTime;

    var reference = form["reference"].FirstOrDefault()?.Trim();
    if (string.IsNullOrWhiteSpace(reference))
        return Results.BadRequest(new { message = "La reference du document est obligatoire." });
    if (reference.Length > 100)
        return Results.BadRequest(new { message = "La référence ne peut pas dépasser 100 caractères." });

    var typeDocument = form["typeDocument"].FirstOrDefault()?.Trim().ToUpperInvariant();
    if (string.IsNullOrWhiteSpace(typeDocument))
        return Results.BadRequest(new { message = "Le type de document est obligatoire." });
    if (typeDocument.Length > 50)
        return Results.BadRequest(new { message = "Le type de document ne peut pas dépasser 50 caractères." });

    var description = form["description"].FirstOrDefault()?.Trim();
    if (string.IsNullOrWhiteSpace(description))
        return Results.BadRequest(new { message = "La description du document est obligatoire." });
    if (description.Length > 255)
        return Results.BadRequest(new { message = "La description ne peut pas dépasser 255 caractères." });

    var typeDocumentExists = await db.Sets.TypesDocuments
        .AnyAsync(t => t.Code == typeDocument && t.Actif, cancellationToken);
    if (!typeDocumentExists)
        return Results.BadRequest(new { message = "Le type de document selectionne est invalide ou inactif." });

    var documentId = Guid.NewGuid();
    var bucketName = configuration["MinIO:DocumentsBucketName"]
        ?? configuration["MinIO:BucketName"]
        ?? "ms-documents";

    var safeFileName = Path.GetFileName(file.FileName);
    var objectKey = $"declaration-importation/dossiers/{dossierId}/{Guid.NewGuid():N}_{safeFileName}";

    await using var stream = file.OpenReadStream();
    await storage.UploadAsync(bucketName, objectKey, stream, file.ContentType, cancellationToken);

    var document = new Document
    {
        Id = documentId,
        DossierId = dossierId,
        Date = documentDate,
        Reference = reference,
        TypeDocument = typeDocument,
        Description = description,
        ObjectKey = objectKey,
        ContentType = file.ContentType,
        FileSize = file.Length,
        CreerLe = DateTime.UtcNow,
        ModifierLe = DateTime.UtcNow
    };

    await documentRepository.AddAsync(document, cancellationToken);

    return Results.Created($"/api/v1/dossiers/{dossierId}/documents/{document.Id}", new
    {
        document.Id,
        document.DossierId,
        document.Date,
        document.Reference,
        document.TypeDocument,
        document.Description,
        document.ContentType,
        document.FileSize,
        document.CreerLe
    });
})
    .WithName("UploadDossierDocument")
    .WithTags("Documents")
    .DisableAntiforgery();

app.MapGet("/api/v1/dossiers/{dossierId:guid}/documents", async (
    Guid dossierId,
    IDocumentRepository documentRepository,
    CancellationToken cancellationToken) =>
{
    var documents = await documentRepository.GetByDossierIdAsync(dossierId, cancellationToken);
    var result = documents.Select(document => new
        {
            document.Id,
            document.DossierId,
            document.Date,
            document.Reference,
            document.TypeDocument,
            document.Description,
            document.ContentType,
            document.FileSize,
            document.CreerLe
        })
        .ToList();

    return Results.Ok(result);
})
    .WithName("GetDossierDocuments")
    .WithTags("Documents");

app.MapGet("/api/v1/dossiers/{dossierId:guid}/documents/{documentId:guid}/download", async (
    Guid dossierId,
    Guid documentId,
    IDocumentRepository documentRepository,
    IObjectStorageService storage,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    var document = await documentRepository.GetByIdAsync(documentId, cancellationToken);
    if (document == null || document.DossierId != dossierId)
        return Results.NotFound();

    var bucketName = configuration["MinIO:DocumentsBucketName"]
        ?? configuration["MinIO:BucketName"]
        ?? "ms-documents";
    var stream = await storage.GetObjectAsync(bucketName, document.ObjectKey, cancellationToken);
    var contentType = string.IsNullOrWhiteSpace(document.ContentType)
        ? "application/octet-stream"
        : document.ContentType;
    var fileName = string.IsNullOrWhiteSpace(document.Description)
        ? "document"
        : document.Description;

    return Results.File(stream, contentType, fileName);
})
    .WithName("DownloadDossierDocument")
    .WithTags("Documents");

app.MapDelete("/api/v1/dossiers/{dossierId:guid}/documents/{documentId:guid}", async (
    Guid dossierId,
    Guid documentId,
    IDocumentRepository documentRepository,
    IObjectStorageService storage,
    IConfiguration configuration,
    CancellationToken cancellationToken) =>
{
    var document = await documentRepository.GetByIdAsync(documentId, cancellationToken);
    if (document == null || document.DossierId != dossierId)
        return Results.NotFound();

    var bucketName = configuration["MinIO:DocumentsBucketName"]
        ?? configuration["MinIO:BucketName"]
        ?? "ms-documents";
    await storage.DeleteAsync(bucketName, document.ObjectKey, cancellationToken);
    await documentRepository.DeleteAsync(documentId, cancellationToken);
    return Results.NoContent();
})
    .WithName("DeleteDossierDocument")
    .WithTags("Documents");

// ===== API RÃƒÂ©fÃƒÂ©rentiel (pour client Angular) =====
app.MapGet("/api/v1/referentiel/pays", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.Pays.AsNoTracking().Where(p => p.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(p => p.Code.Contains(term) || p.Nom.Contains(term));
    }

    var list = await query.OrderBy(p => p.Nom).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielPays")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/departements", async (DossierDbContext db) =>
{
    var list = await db.Sets.Departments.Where(d => d.Actif).OrderBy(d => d.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielDepartements")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/devises", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.Devises.AsNoTracking().Where(d => d.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(d => d.Code.Contains(term) || d.Nom.Contains(term));
    }

    var list = await query.OrderBy(d => d.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielDevises")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/etats", async (DossierDbContext db) =>
{
    var list = await db.Sets.Etats.Where(e => e.Actif).OrderBy(e => e.CodeEcran).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielEtats")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/modules", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.Modules.AsNoTracking().Where(m => m.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(m => m.Code.Contains(term) || m.Nom.Contains(term));
    }

    var list = await query.OrderBy(m => m.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielModules")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/modes-transport", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.Modules.AsNoTracking().Where(m => m.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(m => m.Code.Contains(term) || m.Nom.Contains(term));
    }

    var list = await query.OrderBy(m => m.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielModesTransport")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/incoterms", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.Incoterms.AsNoTracking().Where(i => i.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(i => i.Code.Contains(term) || i.Description.Contains(term));
    }

    var list = await query.OrderBy(i => i.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielIncoterms")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/relationsfournisseurs", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.RelationsFournisseur.AsNoTracking().Where(r => r.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(r => r.Code.Contains(term) || r.Description.Contains(term));
    }

    var list = await query.OrderBy(r => r.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielRelationsFournisseurs")
    .WithTags("Referentiel");

async Task<IResult> GetModalitesPaiements(DossierDbContext db, string? search, int? take)
{
    var query = db.Sets.ModalitesPaiements.AsNoTracking().Where(m => m.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(m => m.Code.Contains(term) || m.Description.Contains(term));
    }

    var list = await query.OrderBy(m => m.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
}

app.MapGet("/api/v1/referentiel/modalites-paiements", GetModalitesPaiements)
    .WithName("GetReferentielModalitesPaiements")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/modalitespaiements", GetModalitesPaiements)
    .WithName("GetReferentielModalitesPaiementsAlias")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/incotermsmodedetransports", async (DossierDbContext db, Guid? modeDeTransportId) =>
{
    var query = db.Sets.IncotermsModeDeTransports.AsNoTracking();
    if (modeDeTransportId.HasValue)
    {
        query = query.Where(item => item.ModeDeTransportId == modeDeTransportId.Value);
    }

    var list = await query
        .Select(item => new
        {
            item.Id,
            item.IncotermId,
            item.ModeDeTransportId
        })
        .ToListAsync();

    return Results.Ok(list);
})
    .WithName("GetReferentielIncotermsModesDeTransports")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/type-transports", async (DossierDbContext db) =>
{
    var list = await db.Sets.TypeTransports.Where(t => t.Actif).OrderBy(t => t.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielTypeTransports")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/unites-statistiques", async (DossierDbContext db) =>
{
    var list = await db.Sets.UniteStatistiques.Where(u => u.Actif).OrderBy(u => u.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielUnitesStatistiques")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/unites-chargement", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.UniteDeChargements.AsNoTracking().Where(u => u.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(u => u.Code.Contains(term) || u.Nom.Contains(term));
    }

    var list = await query.OrderBy(u => u.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielUnitesChargement")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/bureaux-douanes", async (DossierDbContext db, string? search, int? take) =>
{
    var query = db.Sets.BureauxDouanes.AsNoTracking().Where(b => b.Actif);
    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(b => b.Code.Contains(term) || b.Description.Contains(term));
    }

    var list = await query.OrderBy(b => b.Code).Take(NormalizeReferentielTake(take, search)).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielBureauxDouanes")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/aeroports", async (DossierDbContext db, string? search, string? pays, int? take) =>
{
    var query = db.Sets.Aeroports
        .AsNoTracking()
        .Where(a => a.Actif);

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(a => a.Code.Contains(term) || a.Nom.Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(pays))
    {
        var country = pays.Trim();
        if (Guid.TryParse(country, out var countryId))
        {
            query = query.Where(a => a.PaysId == countryId);
        }
        else
        {
            query = query.Where(a => a.Pays != null && (a.Pays.Code == country || a.Pays.Nom.Contains(country)));
        }
    }

    var list = await query
        .OrderBy(a => a.Code)
        .Take(NormalizeReferentielTake(take, search))
        .Select(a => new
        {
            a.Id,
            a.Code,
            a.Nom,
            a.PaysId,
            PaysCode = a.Pays != null ? a.Pays.Code : null,
            PaysNom = a.Pays != null ? a.Pays.Nom : null,
            a.Actif
        })
        .ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielAeroports")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/ports", async (DossierDbContext db, string? search, string? pays, int? take) =>
{
    var query = db.Sets.Ports
        .AsNoTracking()
        .Where(p => p.Actif);

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(p => p.Code.Contains(term) || p.Nom.Contains(term));
    }

    if (!string.IsNullOrWhiteSpace(pays))
    {
        var country = pays.Trim();
        if (Guid.TryParse(country, out var countryId))
        {
            query = query.Where(p => p.PaysId == countryId);
        }
        else
        {
            query = query.Where(p => p.Pays != null && (p.Pays.Code == country || p.Pays.Nom.Contains(country)));
        }
    }

    var list = await query
        .OrderBy(p => p.Code)
        .Take(NormalizeReferentielTake(take, search))
        .Select(p => new
        {
            p.Id,
            p.Code,
            p.Nom,
            p.PaysId,
            PaysCode = p.Pays != null ? p.Pays.Code : null,
            PaysNom = p.Pays != null ? p.Pays.Nom : null,
            p.Type,
            p.Actif
        })
        .ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielPorts")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/corridors", async (DossierDbContext db) =>
{
    var list = await db.Sets.Corridors.Where(c => c.Actif).OrderBy(c => c.Code).ToListAsync();
    return Results.Ok(list);
}).WithName("GetReferentielCorridors");

app.MapGet("/api/v1/referentiel/sections-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.SectionTarifaires.Where(s => s.Actif).OrderBy(s => s.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielSectionsTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/chapitres-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.ChapitreTarifaires.Where(c => c.Actif).OrderBy(c => c.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielChapitresTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/divisions-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.DivisionTarifaires.Where(d => d.Actif).OrderBy(d => d.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielDivisionsTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/categories-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.CategoriesTarifaires.Where(c => c.Actif).OrderBy(c => c.Code).ToListAsync();
    return Results.Ok(list);
}).WithName("GetReferentielCategoriesTarifaires");

app.MapGet("/api/v1/referentiel/positions-tarifaires", async (DossierDbContext db, string? search, string? regime, int? take) =>
{
    var query = db.Sets.PositionTarifaires
        .AsNoTracking()
        .Where(p => p.Actif);

    var regimeCode = regime?.Trim().ToUpperInvariant();
    if (regimeCode == "DI")
    {
        query = query.Where(p => p.Regime == "DI" || p.Regime == "DI,ASI");
    }

    if (!string.IsNullOrWhiteSpace(search))
    {
        var term = search.Trim();
        query = query.Where(p => p.Code.Contains(term) || p.Description.Contains(term));
    }

    var list = await query
        .OrderBy(p => p.Code)
        .Take(NormalizeReferentielTake(take, search))
        .Select(p => new
        {
            p.Id,
            p.Code,
            p.Description,
            p.CategorieId,
            p.UniteStatistiqueId,
            UniteStatistiqueCode = p.UniteStatistique != null ? p.UniteStatistique.Code : null,
            UniteStatistiqueNom = p.UniteStatistique != null ? p.UniteStatistique.Nom : null,
            p.Regime,
            p.Actif
        })
        .ToListAsync();

    return Results.Ok(list);
})
    .WithName("GetReferentielPositionsTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/types-documents", async (DossierDbContext db) =>
{
    var list = await db.Sets.TypesDocuments
        .AsNoTracking()
        .Where(t => t.Actif)
        .OrderBy(t => t.Libelle)
        .Select(t => new { t.Id, t.Code, Description = t.Libelle, t.Libelle, t.Actif })
        .ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielTypesDocuments")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/routes-nationales", async (DossierDbContext db) =>
{
    var list = await db.Sets.RoutesNationales.Where(r => r.Actif).OrderBy(r => r.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielRoutesNationales")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/routes", async (DossierDbContext db) =>
{
    var list = await db.Sets.Routes.Where(r => r.Actif).OrderBy(r => r.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielRoutes")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/sections", async (DossierDbContext db) =>
{
    var list = await db.Sets.Sections.Where(s => s.Actif).OrderBy(s => s.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielSections")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/troncons", async (DossierDbContext db) =>
{
    var list = await db.Sets.Troncons.Where(t => t.Actif).OrderBy(t => t.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielTroncons")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/taux-de-change", async (DossierDbContext db) =>
{
    var list = await db.Sets.TauxDeChanges.Where(t => t.Actif).OrderBy(t => t.ValideDe).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielTauxDeChange")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/carnets-adresses", async (DossierDbContext db) =>
{
    var list = await db.Sets.CarnetAdresses.Where(c => c.Actif).OrderBy(c => c.Nom).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielCarnetsAdresses")
    .WithTags("Referentiel");

// ==================== FIN MINIMAL APIs ====================

Console.WriteLine("API prÃƒÂªte. Swagger : http://localhost:5205/swagger");
await app.RunAsync();

static string GenerateAmendementNumber(string? noDossier)
{
    var source = string.IsNullOrWhiteSpace(noDossier) ? "DOSSIER" : noDossier.Trim().ToUpperInvariant();
    return $"AMD-{source}-{DateTime.UtcNow:yyyyMMddHHmmss}-{Random.Shared.Next(1000, 9999)}";
}
static int NormalizeReferentielTake(int? take, string? search)
{
    if (!take.HasValue && string.IsNullOrWhiteSpace(search))
    {
        return int.MaxValue;
    }

    var max = string.IsNullOrWhiteSpace(search) ? 500 : 50;
    return Math.Clamp(take ?? 20, 1, max);
}

static string NormalizeCode(string? value)
{
    return value?.Trim().ToUpperInvariant() ?? string.Empty;
}

static bool IsDeclarationDateAuthority(string? partenaire, string? organisation)
{
    var partenaireCode = NormalizeCode(partenaire);
    var organisationCode = NormalizeCode(organisation);

    return partenaireCode is "DGCI" or "DDCI"
        || organisationCode is "SEG0004551" or "SEG0004552";
}

static DateTime CalculateDeclarationDateFin(DateTime dateDebut, string? regime)
{
    return string.Equals(regime?.Trim(), "ASI", StringComparison.OrdinalIgnoreCase)
        ? dateDebut.AddYears(1)
        : dateDebut.AddMonths(6);
}

static HashSet<string> GetRequestedDepartements(HttpContext httpContext)
{
    var values = new[]
    {
        httpContext.Request.Headers["X-Departements"].FirstOrDefault(),
        httpContext.Request.Headers["X-Departement"].FirstOrDefault(),
        httpContext.Request.Headers["X-Organisation-Departement"].FirstOrDefault()
    };

    return values
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .SelectMany(value => value!.Split(new[] { ',', ';', '|' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        .Select(value => NormalizeCode(value))
        .Where(value => !string.IsNullOrWhiteSpace(value))
        .ToHashSet(StringComparer.OrdinalIgnoreCase);
}

static bool IsVisaVisibleForOrganisation(string? visaOrganisation, string organisation, string? regime)
{
    var visaCode = NormalizeCode(visaOrganisation);
    if (string.IsNullOrWhiteSpace(visaCode))
    {
        return false;
    }

    return visaCode == organisation ||
        (
            organisation == "SEG0004551" &&
            visaCode == "SEG0004552" &&
            string.Equals(regime, "DI", StringComparison.OrdinalIgnoreCase)
        );
}

static IReadOnlyList<HistoriqueAmendement> MergeAmendementHistories(IEnumerable<HistoriqueAmendement> existing, IEnumerable<HistoriqueAmendement> computed)
{
    var merged = existing.ToList();
    foreach (var item in computed)
    {
        if (!ContainsHistory(merged, item))
        {
            merged.Add(item);
        }
    }

    return merged;
}

static bool ContainsHistory(IEnumerable<HistoriqueAmendement> histories, HistoriqueAmendement candidate)
{
    return histories.Any(item =>
        string.Equals(item.Action, candidate.Action, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(item.Champ ?? string.Empty, candidate.Champ ?? string.Empty, StringComparison.OrdinalIgnoreCase) &&
        string.Equals(NormalizeHistoryValue(item.AncienneValeur), NormalizeHistoryValue(candidate.AncienneValeur), StringComparison.OrdinalIgnoreCase) &&
        string.Equals(NormalizeHistoryValue(item.NouvelleValeur), NormalizeHistoryValue(candidate.NouvelleValeur), StringComparison.OrdinalIgnoreCase));
}
static List<HistoriqueAmendement> BuildAmendementModificationHistory(Amendement amendement, Dossier currentDossier, string user, DateTime now)
{
    var results = new List<HistoriqueAmendement>();
    var snapshotJson = amendement.AncienDossier?.SnapshotJson;
    if (string.IsNullOrWhiteSpace(snapshotJson))
    {
        return results;
    }

    using var document = System.Text.Json.JsonDocument.Parse(snapshotJson);
    var root = document.RootElement;

    AddChange(results, amendement.Id, "Dossier.Transitaire", JsonText(root, "Transitaire"), currentDossier.Transitaire, user, now);

    var oldCommandes = JsonArray(root, "Commandes");
    var currentCommandes = currentDossier.Commandes.OrderBy(c => c.CreerLe).ThenBy(c => c.ID).ToList();
    var maxCommandes = Math.Max(oldCommandes.Count, currentCommandes.Count);
    for (var i = 0; i < maxCommandes; i++)
    {
        var oldCommande = i < oldCommandes.Count ? oldCommandes[i] : default;
        var currentCommande = i < currentCommandes.Count ? currentCommandes[i] : null;
        var label = currentCommande?.NoFacture ?? JsonText(oldCommande, "NoFacture") ?? $"Commande {i + 1}";

        if (currentCommande is null)
        {
            AddChange(results, amendement.Id, $"Commande[{label}]", "Existante", "Supprimee", user, now);
            continue;
        }

        if (oldCommande.ValueKind == System.Text.Json.JsonValueKind.Undefined)
        {
            AddChange(results, amendement.Id, $"Commande[{label}]", "-", "Ajoutee", user, now);
        }

        AddChange(results, amendement.Id, $"Commande[{label}].NoFacture", JsonText(oldCommande, "NoFacture"), currentCommande.NoFacture, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].Incoterm", JsonText(oldCommande, "Incoterm"), currentCommande.Incoterm, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].Devise", JsonText(oldCommande, "Devise"), currentCommande.Devise, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].PaysProvenance", JsonText(oldCommande, "PaysProvenance"), currentCommande.PaysProvenance, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].PaysDebarquement", JsonText(oldCommande, "PaysDebarquement"), currentCommande.PaysDebarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].PaysDestination", JsonText(oldCommande, "PaysDestination"), currentCommande.PaysDestination, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].DestinationFinale", JsonText(oldCommande, "DestinationFinale"), currentCommande.DestinationFinale, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].BureauDouane", JsonText(oldCommande, "BureauDouane"), currentCommande.BureauDouane, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].DomicilBanque", JsonText(oldCommande, "DomicilBanque"), currentCommande.DomicilBanque, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].DomicilAgence", JsonText(oldCommande, "DomicilAgence"), currentCommande.DomicilAgence, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].DomicilNoCompte", JsonText(oldCommande, "DomicilNoCompte"), currentCommande.DomicilNoCompte, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].FretDevise", JsonText(oldCommande, "FretDevise"), currentCommande.FretDevise, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].AssuranceDevise", JsonText(oldCommande, "AssuranceDevise"), currentCommande.AssuranceDevise, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].AutresChargesDevise", JsonText(oldCommande, "AutresChargesDevise"), currentCommande.AutresChargesDevise, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].ValeurDevise", JsonText(oldCommande, "ValeurDevise"), currentCommande.ValeurDevise, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].ValeurFCFA", JsonText(oldCommande, "ValeurFCFA"), currentCommande.ValeurFCFA, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].MasseBrute", JsonText(oldCommande, "MasseBrute"), currentCommande.MasseBrute, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].MasseNette", JsonText(oldCommande, "MasseNette"), currentCommande.MasseNette, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].Volume", JsonText(oldCommande, "Volume"), currentCommande.Volume, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].PortEmbarquement", JsonText(JsonObject(oldCommande, "Maritime"), "PortEmbarquement"), currentCommande.Maritime?.PortEmbarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].PortDebarquement", JsonText(JsonObject(oldCommande, "Maritime"), "PortDebarquement"), currentCommande.Maritime?.PortDebarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].AeroportEmbarquement", JsonText(JsonObject(oldCommande, "Aerien"), "AeroportEmbarquement"), currentCommande.Aerien?.AeroportEmbarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].AeroportDebarquement", JsonText(JsonObject(oldCommande, "Aerien"), "AeroportDebarquement"), currentCommande.Aerien?.AeroportDebarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].RouteNationale", JsonText(JsonObject(oldCommande, "Routier"), "RouteNationale"), currentCommande.Routier?.RouteNationale, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].FleuveEmbarquement", JsonText(JsonObject(oldCommande, "Fluvial"), "FleuveEmbarquement"), currentCommande.Fluvial?.FleuveEmbarquement, user, now);
        AddChange(results, amendement.Id, $"Commande[{label}].FleuveDebarquement", JsonText(JsonObject(oldCommande, "Fluvial"), "FleuveDebarquement"), currentCommande.Fluvial?.FleuveDebarquement, user, now);

        var oldLignes = JsonArray(oldCommande, "LignesCommandes");
        var currentLignes = currentCommande.LignesCommandes.OrderBy(l => l.NoLigne).ThenBy(l => l.ID).ToList();
        var maxLignes = Math.Max(oldLignes.Count, currentLignes.Count);
        for (var j = 0; j < maxLignes; j++)
        {
            var oldLigne = j < oldLignes.Count ? oldLignes[j] : default;
            var currentLigne = j < currentLignes.Count ? currentLignes[j] : null;
            var lineLabel = currentLigne?.NoLigne.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? JsonText(oldLigne, "NoLigne") ?? (j + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);

            if (currentLigne is null)
            {
                AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}]", "Existante", "Supprimee", user, now);
                continue;
            }

            if (oldLigne.ValueKind == System.Text.Json.JsonValueKind.Undefined)
            {
                AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}]", "-", "Ajoutee", user, now);
            }

            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].PositionTarifaire", JsonText(oldLigne, "PositionTarifaire"), currentLigne.PositionTarifaire, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].Marque", JsonText(oldLigne, "Marque"), currentLigne.Marque, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].MasseBrute", JsonText(oldLigne, "MasseBrute"), currentLigne.MasseBrute, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].MasseNette", JsonText(oldLigne, "MasseNette"), currentLigne.MasseNette, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].Volume", JsonText(oldLigne, "Volume"), currentLigne.Volume, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].Quantite", JsonText(oldLigne, "Quantite"), currentLigne.Quantite, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].PrixUnitaire", JsonText(oldLigne, "PrixUnitaire"), currentLigne.PrixUnitaire, user, now);
            AddChange(results, amendement.Id, $"Ligne[{label}/{lineLabel}].ValeurDevise", JsonText(oldLigne, "ValeurDevise"), currentLigne.ValeurDevise, user, now);
        }
    }

    return results;
}

static void AddChange(List<HistoriqueAmendement> results, Guid amendementId, string champ, object? oldValue, object? newValue, string user, DateTime now)
{
    var oldText = NormalizeHistoryValue(oldValue);
    var newText = NormalizeHistoryValue(newValue);
    if (HistoryValuesEqual(oldText, newText))
    {
        return;
    }

    results.Add(new HistoriqueAmendement
    {
        AmendementId = amendementId,
        Action = "MODIFICATION",
        Champ = champ,
        AncienneValeur = string.IsNullOrWhiteSpace(oldText) ? "-" : oldText,
        NouvelleValeur = string.IsNullOrWhiteSpace(newText) ? "-" : newText,
        Auteur = user,
        DateAction = now,
        CreerLe = now,
        CreerPar = user
    });
}

static bool HistoryValuesEqual(object? oldValue, object? newValue)
{
    return string.Equals(
        NormalizeHistoryValue(oldValue),
        NormalizeHistoryValue(newValue),
        StringComparison.OrdinalIgnoreCase);
}

static string NormalizeHistoryValue(object? value)
{
    switch (value)
    {
        case null:
            return string.Empty;
        case decimal decimalValue:
            return decimalValue.ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture);
        case double doubleValue:
            return Convert.ToDecimal(doubleValue).ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture);
        case float floatValue:
            return Convert.ToDecimal(floatValue).ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture);
        case DateTime dateValue:
            return dateValue.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
    }

    var text = value.ToString()?.Trim() ?? string.Empty;
    if (decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out var parsedDecimal) ||
        decimal.TryParse(text, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.CurrentCulture, out parsedDecimal))
    {
        return parsedDecimal.ToString("0.#####", System.Globalization.CultureInfo.InvariantCulture);
    }

    if (DateTime.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AssumeLocal, out var parsedDate) ||
        DateTime.TryParse(text, System.Globalization.CultureInfo.CurrentCulture, System.Globalization.DateTimeStyles.AssumeLocal, out parsedDate))
    {
        return parsedDate.ToString("yyyy-MM-dd HH:mm:ss", System.Globalization.CultureInfo.InvariantCulture);
    }

    return text;
}

static List<System.Text.Json.JsonElement> JsonArray(System.Text.Json.JsonElement element, string propertyName)
{
    if (element.ValueKind == System.Text.Json.JsonValueKind.Undefined || element.ValueKind == System.Text.Json.JsonValueKind.Null)
    {
        return new List<System.Text.Json.JsonElement>();
    }

    if (!TryGetJsonProperty(element, propertyName, out var property) || property.ValueKind != System.Text.Json.JsonValueKind.Array)
    {
        return new List<System.Text.Json.JsonElement>();
    }

    return property.EnumerateArray().ToList();
}

static System.Text.Json.JsonElement JsonObject(System.Text.Json.JsonElement element, string propertyName)
{
    if (element.ValueKind == System.Text.Json.JsonValueKind.Undefined || element.ValueKind == System.Text.Json.JsonValueKind.Null)
    {
        return default;
    }

    return TryGetJsonProperty(element, propertyName, out var property) && property.ValueKind == System.Text.Json.JsonValueKind.Object
        ? property
        : default;
}

static string? JsonText(System.Text.Json.JsonElement element, string propertyName)
{
    if (element.ValueKind == System.Text.Json.JsonValueKind.Undefined || element.ValueKind == System.Text.Json.JsonValueKind.Null)
    {
        return null;
    }

    if (!TryGetJsonProperty(element, propertyName, out var property) || property.ValueKind == System.Text.Json.JsonValueKind.Null || property.ValueKind == System.Text.Json.JsonValueKind.Undefined)
    {
        return null;
    }

    return property.ValueKind == System.Text.Json.JsonValueKind.String
        ? property.GetString()
        : property.ToString();
}

static bool TryGetJsonProperty(System.Text.Json.JsonElement element, string propertyName, out System.Text.Json.JsonElement property)
{
    if (element.TryGetProperty(propertyName, out property))
    {
        return true;
    }

    var camelCase = char.ToLowerInvariant(propertyName[0]) + propertyName[1..];
    return element.TryGetProperty(camelCase, out property);
}

static bool IsAdministrator(HttpContext context)
{
    var roles = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
    var forwardedRoles = context.Request.Headers["X-User-Roles"].FirstOrDefault();
    if (!string.IsNullOrWhiteSpace(forwardedRoles))
    {
        foreach (var role in forwardedRoles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
        {
            roles.Add(role);
        }
    }

    foreach (var claim in context.User.Claims.Where(claim =>
                 claim.Type == System.Security.Claims.ClaimTypes.Role || claim.Type is "role" or "roles"))
    {
        if (!string.IsNullOrWhiteSpace(claim.Value))
        {
            roles.Add(claim.Value.Trim());
        }
    }

    return roles.Contains("Admin");
}

static void ForwardIdentityHeaders(HttpContext source, HttpRequestMessage destination)
{
    foreach (var headerName in new[]
             {
                 "X-User-Code", "X-User-Name", "X-User-Roles", "X-User-Permissions",
                 "X-Organisation-Code", "X-Organisation-Name", "X-Organisation-Type", "X-Auth-Method"
             })
    {
        if (source.Request.Headers.TryGetValue(headerName, out var values))
        {
            destination.Headers.TryAddWithoutValidation(headerName, values.ToArray());
        }
    }
}

public sealed record CreateAmendementRequest(
    string? TypeAmendement,
    string? Motif,
    string? Observation,
    int? Prorogation);

public sealed record AmendementListItem(
    Guid Id,
    Guid DossierId,
    string? NumeroAmendement,
    string TypeAmendement,
    int Etat,
    string? Motif,
    int? Prorogation,
    DateTime DateDemande,
    DateTime? DateValidation,
    string? CreerPar);

public sealed record SignerDossierRequest(
    string? Organisation,
    string? Message,
    string? Licence,
    string? VisaContenue,
    string? Decision);

public sealed record DeclarationVisaListItem(
    Guid Id,
    string? NoDossier,
    int Etat,
    string? Regime,
    string? Departement,
    string? Transitaire,
    string? ImportateurNom,
    string? ImportateurNIU,
    string? ExportateurNom,
    string? ModeDeTransport,
    string? NoFacture,
    string? Intitule,
    Guid VisaId,
    string? VisaPartenaire,
    string? VisaOrganisation,
    bool VisaOK,
    bool PeutSigner,
    DateTime VisaTimestamp,
    DateTime CreerLe);

public sealed record PagedResult<T>(
    IReadOnlyList<T> Items,
    int Page,
    int PageSize,
    int TotalItems,
    int TotalPages);

public sealed record DeclarationConsumptionResponse(
    bool Consumed,
    System.Text.Json.JsonElement Assurances);
















