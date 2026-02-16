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
using Microsoft.AspNetCore.Http.Json;

var builder = WebApplication.CreateBuilder(args);
Debug.WriteLine("Starting configuration...");
Console.WriteLine("Starting configuration...");

builder.Services.AddAutoMapper(typeof(MappingProfile));

// CORS : * = accepter tout
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder => // Renomm� 'builder' en 'policyBuilder' pour �viter conflit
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
        Title = "API Déclaration d'importation",
        Version = "v1",
        Description = "API du microservice déclaration d'importation : dossiers, commandes, lignes de commande et référentiels (pays, devises, modules, etc.)."
    });
    options.OperationFilter<SwaggerOperationDescriptionsFilter>();
});
Debug.WriteLine("Swagger configured.");
Console.WriteLine("Swagger configured.");

// JSON : convertisseur Guid tolérant (chaînes avec espaces, formats courants)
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
    // Cr�er une port�e pour r�soudre les services Scoped
    using (var scope = app.Services.CreateScope())
    {
        Console.WriteLine("Attempting to resolve IDatabaseMigrator...");
        var services = scope.ServiceProvider;
        foreach (var service in services.GetService<IEnumerable<ServiceDescriptor>>())
        {
            Console.WriteLine($"Registered service: {service.ServiceType.FullName}");
        }
        var migrator = services.GetRequiredService<IDatabaseMigrator>();
        Console.WriteLine("Successfully resolved IDatabaseMigrator.");
        migrator.MigrateAsync().GetAwaiter().GetResult();
        Debug.WriteLine("Migrations applied successfully.");
        Console.WriteLine("Migrations applied successfully.");
    }
}
catch (Exception ex)
{
    Debug.WriteLine($"Failed to apply migrations: {ex.Message}");
    Console.WriteLine($"Failed to apply migrations: {ex.Message}");
    // D�cider si l'application doit s'arr�ter ou continuer
    if (!app.Environment.IsDevelopment())
        throw;
    // En Development : continuer pour permettre d'ouvrir Swagger (ex. SQL non démarré)
    Console.WriteLine("Démarrage poursuivi sans migrations. Vérifiez la connexion SQL (ex. Server=localhost,1420).");
}
// ===================================

// Configure the HTTP request pipeline — Swagger toujours disponible
app.UseSwagger();
app.UseSwaggerUI();

app.UseCors("AllowAllOrigins"); // Utiliser la politique CORS

// Enregistrer le service auprès de Consul
app.UseConsulServiceDiscovery();
Debug.WriteLine("Consul service discovery configured.");
Console.WriteLine("Consul service discovery configured.");

// Mapper le endpoint Health Check
app.MapHealthChecks("/health");
Debug.WriteLine("Health check endpoint mapped.");
Console.WriteLine("Health check endpoint mapped.");

// ==================== MINIMAL APIs ====================

// ===== Endpoint Racine =====
app.MapGet("/", () => Results.Ok(new { message = "Le service déclaration d'importation fonctionne", version = "v1.0.8", status = "OK" }))
    .WithName("ServiceStatus")
    .WithTags("Health");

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
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la r�cup�ration des commandes.");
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
            return Results.NotFound(new { message = $"Commande non trouv�e avec l'ID : {id}" });
        }
        return Results.Ok(commande);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la récupération de la commande.");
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
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la cr�ation de la commande.");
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
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la mise � jour de la commande.");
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
            return Results.NotFound(new { message = $"Aucune commande trouv�e pour le dossier : {dossierId}" });
        }
        return Results.Ok(commande);
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500, title: "Une erreur est survenue lors de la r�cup�ration de la commande.");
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

app.MapPost("/api/v1/dossiers", async ([FromBody] CreateDossierDto dossierDto, IDossierService dossierService) =>
{
    try
    {
        var createdDossier = await dossierService.CreateDossierAsync(dossierDto);
        return Results.Created($"/api/v1/dossiers/{createdDossier.ID}", createdDossier);
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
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

app.MapDelete("/api/v1/dossiers/{id:guid}", async (Guid id, IDossierService dossierService) =>
{
    await dossierService.DeleteDossierAsync(id);
    return Results.NoContent();
})
    .WithName("DeleteDossier")
    .WithTags("Dossiers");

app.MapPost("/api/v1/dossiers/{id:guid}/soumettre", async (Guid id, IMediator mediator) =>
{
    try
    {
        var command = new SubmitDossierCommand(id);
        var numero = await mediator.Send(command);
        return Results.Ok(new { numero, message = "Dossier soumis avec succès" });
    }
    catch (InvalidOperationException ex)
    {
        return Results.BadRequest(new { message = ex.Message });
    }
    catch (Exception ex)
    {
        return Results.Problem(detail: ex.Message, statusCode: 500);
    }
})
    .WithName("SoumettreDossier")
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
    var createdLigne = await ligneService.CreateLigneCommandeAsync(ligneDto);
    return Results.Created($"/api/v1/lignecommande/{createdLigne.ID}", createdLigne);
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
    if (id != ligneDto.ID)
    {
        return Results.BadRequest();
    }
    await ligneService.UpdateLigneCommandeAsync(ligneDto);
    return Results.NoContent();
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

// ===== API Référentiel (pour client Angular) =====
app.MapGet("/api/v1/referentiel/pays", async (DossierDbContext db) =>
{
    var list = await db.Sets.Pays.Where(p => p.Actif).OrderBy(p => p.Nom).ToListAsync();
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

app.MapGet("/api/v1/referentiel/devises", async (DossierDbContext db) =>
{
    var list = await db.Sets.Devises.Where(d => d.Actif).OrderBy(d => d.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielDevises")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/modules", async (DossierDbContext db) =>
{
    var list = await db.Sets.Modules.Where(m => m.Actif).OrderBy(m => m.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielModules")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/incoterms", async (DossierDbContext db) =>
{
    var list = await db.Sets.Incoterms.Where(i => i.Actif).OrderBy(i => i.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielIncoterms")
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

app.MapGet("/api/v1/referentiel/unites-chargement", async (DossierDbContext db) =>
{
    var list = await db.Sets.UniteDeChargements.Where(u => u.Actif).OrderBy(u => u.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielUnitesChargement")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/bureaux-douanes", async (DossierDbContext db) =>
{
    var list = await db.Sets.BureauxDouanes.Where(b => b.Actif).OrderBy(b => b.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielBureauxDouanes")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/aeroports", async (DossierDbContext db) =>
{
    var list = await db.Sets.Aeroports.Where(a => a.Actif).OrderBy(a => a.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielAeroports")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/ports", async (DossierDbContext db) =>
{
    var list = await db.Sets.Ports.Where(p => p.Actif).OrderBy(p => p.Code).ToListAsync();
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
    var list = await db.Sets.SectionTariffaires.Where(s => s.Actif).OrderBy(s => s.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielSectionsTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/chapitres-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.ChapitreTariffaires.Where(c => c.Actif).OrderBy(c => c.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielChapitresTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/divisions-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.DivisionTariffaires.Where(d => d.Actif).OrderBy(d => d.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielDivisionsTarifaires")
    .WithTags("Referentiel");

app.MapGet("/api/v1/referentiel/categories-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.CategoriesTariffaires.Where(c => c.Actif).OrderBy(c => c.Code).ToListAsync();
    return Results.Ok(list);
}).WithName("GetReferentielCategoriesTarifaires");

app.MapGet("/api/v1/referentiel/positions-tarifaires", async (DossierDbContext db) =>
{
    var list = await db.Sets.PositionTariffaires.Where(p => p.Actif).OrderBy(p => p.Code).ToListAsync();
    return Results.Ok(list);
})
    .WithName("GetReferentielPositionsTarifaires")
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

Console.WriteLine("API prête. Swagger : http://localhost:5205/swagger");
await app.RunAsync();

