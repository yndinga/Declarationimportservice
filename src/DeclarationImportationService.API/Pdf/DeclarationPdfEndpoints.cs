using System.Net.Mime;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Constants;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DeclarationImportationService.API.Pdf;

public static class DeclarationPdfEndpoints
{
    public static void MapDeclarationPdf(this WebApplication app) => app.MapGet(
        "/api/v1/dossiers/{id:guid}/pdf", GetPdf)
        .WithName("GetDeclarationPdf")
        .WithTags("Dossiers")
        .Produces(StatusCodes.Status200OK, contentType: "application/pdf")
        .Produces(StatusCodes.Status404NotFound)
        .Produces(StatusCodes.Status409Conflict);

    public static async Task<IResult> GetPdf(Guid id, IDossierService dossiers, DossierDbContext db,
        ICurrentUserService user, DeclarationPdfDocument renderer, IConfiguration configuration,
        HttpContext context, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(user.OrganisationCode)) return Results.Unauthorized();
        Application.DTOs.DossierDto? dossier;
        try { dossier = await dossiers.GetDossierByIdAsync(id); }
        catch (KeyNotFoundException) { return Results.NotFound(); }
        if (dossier is null) return Results.NotFound();

        var visas = await db.Sets.VisaDossiers.AsNoTracking().Where(v => v.DossierId == id)
            .OrderBy(v => v.Partenaire).ThenBy(v => v.Organisation).ToListAsync(cancellationToken);
        var organisation = user.OrganisationCode.Trim();
        bool Assigned(string? code) => string.Equals(code?.Trim(), organisation, StringComparison.OrdinalIgnoreCase)
            || (organisation.Equals("SEG0004551", StringComparison.OrdinalIgnoreCase)
                && code?.Trim().Equals("SEG0004552", StringComparison.OrdinalIgnoreCase) == true
                && dossier.Regime?.Trim().Equals("DI", StringComparison.OrdinalIgnoreCase) == true);
        var actor = string.Equals(dossier.OCRE?.Trim(), organisation, StringComparison.OrdinalIgnoreCase)
            || string.Equals(dossier.Transitaire?.Trim(), organisation, StringComparison.OrdinalIgnoreCase);
        if (!actor && !visas.Any(v => Assigned(v.Organisation))) return Results.NotFound();
        if (dossier.Etat != DossierEtatCodes.SigneLegacy
            || dossier.Regime?.Trim().ToUpperInvariant() is not ("DI" or "ASI"))
            return Results.Conflict(new { message = "Le PDF est disponible uniquement pour une DI ou ASI signée." });

        var mode = await db.Set<Domain.Models.Referentiel.ModeDeTransport>().AsNoTracking()
            .Where(m => m.Code == dossier.ModeDeTransport).Select(m => m.Nom).FirstOrDefaultAsync(cancellationToken);
        var pays = await db.Sets.Pays.AsNoTracking()
            .Where(p => p.Code == dossier.ImportateurPays || p.Code == dossier.ExportateurPays)
            .ToDictionaryAsync(p => p.Code, p => p.Nom, cancellationToken);
        string Country(string? code) => code is not null && pays.TryGetValue(code, out var name) ? name : code ?? "-";
        var portail = configuration["DeclarationPdf:PortailBaseUrl"] ?? "http://srv-guot-cont.gumar.local:8088";
        var verificationUrl = portail.TrimEnd('/') + "/verification/declaration/" + id;
        cancellationToken.ThrowIfCancellationRequested();
        var pdf = renderer.Generate(new(dossier, actor ? visas : visas.Where(v => Assigned(v.Organisation)).ToArray(),
            mode ?? dossier.ModeDeTransport ?? "-", Country(dossier.ImportateurPays), Country(dossier.ExportateurPays), verificationUrl));
        context.Response.Headers.CacheControl = "private, no-store";
        context.Response.Headers.ContentDisposition = new ContentDisposition
        {
            Inline = true,
            FileName = $"{dossier.Regime}-{id:N}.pdf"
        }.ToString();
        return Results.File(pdf, "application/pdf");
    }
}
