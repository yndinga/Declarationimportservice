using GuotDossierImportation.Application;
using GuotDossierImportation.Application.Common.Mappings;
using GuotDossierImportation.Infrastructure;
using Microsoft.Extensions.Logging;
using MediatR;
using System.Reflection;
using System.Diagnostics;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
Debug.WriteLine("Starting configuration...");
Console.WriteLine("Starting configuration...");

builder.Services.AddAutoMapper(typeof(MappingProfile));

// Ajouter les services CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins",
        policyBuilder => // Renommé 'builder' en 'policyBuilder' pour éviter conflit
        {
            policyBuilder.AllowAnyOrigin()
                   .AllowAnyMethod()
                   .AllowAnyHeader();
        });
});

builder.Services.AddControllers();

builder.Logging.ClearProviders();
builder.Logging.AddConsole();
builder.Logging.AddDebug();
builder.Logging.AddConfiguration(builder.Configuration.GetSection("Logging"));

// Configuration de MediatR
builder.Services.AddMediatR(cfg => {
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
    cfg.RegisterServicesFromAssembly(typeof(GuotDossierImportation.Application.ApplicationDependencyInjection).Assembly);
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

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
Debug.WriteLine("Swagger configured.");
Console.WriteLine("Swagger configured.");

var app = builder.Build();
Debug.WriteLine("App built.");
Console.WriteLine("App built.");

// === Appliquer les migrations ici ===
Debug.WriteLine("Applying migrations...");
Console.WriteLine("Applying migrations...");
try
{
    // Créer une portée pour résoudre les services Scoped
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
    // Décider si l'application doit s'arrêter ou continuer
    throw; // Renvoyer l'exception pour arrêter le démarrage
}
// ===================================

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAllOrigins"); // Utiliser la politique CORS

app.MapControllers();

await app.RunAsync();

