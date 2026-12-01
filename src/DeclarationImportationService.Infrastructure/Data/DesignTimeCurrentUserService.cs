using DeclarationImportationService.Application.Interfaces;

namespace DeclarationImportationService.Infrastructure.Data;

internal sealed class DesignTimeCurrentUserService : ICurrentUserService
{
    public string UserName => "System";
    public string OrganisationCode => "SYSTEM";
    public string OrganisationType => string.Empty;
    public IReadOnlyCollection<string> Roles => Array.Empty<string>();
}
