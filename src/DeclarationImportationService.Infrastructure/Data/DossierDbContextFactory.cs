using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace DeclarationImportationService.Infrastructure.Data;

public class DossierDbContextFactory : IDesignTimeDbContextFactory<DossierDbContext>
{
    public DossierDbContext CreateDbContext(string[] args)
    {
        var projectRoot = Directory.GetCurrentDirectory();
        for (var i = 0; i < 6; i++)
        {
            if (File.Exists(Path.Combine(projectRoot, "appsettings.json")))
            {
                break;
            }

            projectRoot = Path.GetDirectoryName(projectRoot) ?? projectRoot;
        }

        var configuration = new ConfigurationBuilder()
            .SetBasePath(projectRoot)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile(Path.Combine("src", "DeclarationImportationService.API", "appsettings.json"), optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DossierConnect")
            ?? "Server=localhost,1420;Database=MS_DECLARATION;User Id=sa;Password=DevStrongPwd@123;TrustServerCertificate=True;";

        var optionsBuilder = new DbContextOptionsBuilder<DossierDbContext>();
        optionsBuilder.UseSqlServer(connectionString);

        return new DossierDbContext(optionsBuilder.Options, new DesignTimeCurrentUserService());
    }
}
