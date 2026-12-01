namespace DeclarationImportationService.Application.Interfaces;

/// <summary>
/// Utilisateur courant (audit CreerPar / ModifierPar via headers Gateway).
/// </summary>
public interface ICurrentUserService
{
    string UserName { get; }
    string OrganisationCode { get; }
    string OrganisationType { get; }
    IReadOnlyCollection<string> Roles { get; }
}
