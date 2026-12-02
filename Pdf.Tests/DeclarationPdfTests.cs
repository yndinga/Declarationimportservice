using System.Text;
using DeclarationImportationService.API.Pdf;
using DeclarationImportationService.Application.DTOs;
using DeclarationImportationService.Application.Interfaces;
using DeclarationImportationService.Domain.Models;
using DeclarationImportationService.Infrastructure.Data;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using PdfSharp.Pdf.IO;
using Xunit;

namespace DeclarationPdf.Tests;

public class DeclarationPdfTests
{
    [Theory]
    [InlineData(3, 1)]
    [InlineData(45, 2)]
    public void Pdf_has_embedded_fonts_A4_layout_and_paginated_visas(int count, int minimumPages)
    {
        var dossier = Sample();
        var visas = Enumerable.Range(1, count).Select(i => new VisaDossier
        {
            DossierId = dossier.ID, Partenaire = $"PARTENAIRE {i:00}", Organisation = "BANQUE",
            VisaOK = true, Licence = $"LICENCE-{i:00}", Timestamp = new(2026, 12, 2)
        }).ToArray();
        var bytes = new DeclarationPdfDocument().Generate(new(dossier, visas, "FLUVIAL", "CONGO", "GABON",
            $"http://srv-guot-cont.gumar.local:8088/verification/declaration/{dossier.ID}"));
        Assert.Equal("%PDF-", Encoding.ASCII.GetString(bytes, 0, 5));
        using var stream = new MemoryStream(bytes);
        using var pdf = PdfReader.Open(stream, PdfDocumentOpenMode.Import);
        Assert.True(pdf.PageCount >= minimumPages);
        if (count == 3) Assert.Equal(1, pdf.PageCount);
        Assert.InRange(pdf.Pages[0].Width.Millimeter, 209, 211);
        Assert.InRange(pdf.Pages[0].Height.Millimeter, 296, 298);
        Assert.Contains("/FontFile2", Encoding.Latin1.GetString(bytes));
        var images = pdf.Pages.Cast<PdfSharp.Pdf.PdfPage>().Select(p => p.Elements.GetDictionary("/Resources")?.Elements.GetDictionary("/XObject")?.Elements.Count ?? 0).Sum();
        Assert.True(images >= 4, "Logo, QR code, signature et certifications doivent être intégrés.");
        var output = Environment.GetEnvironmentVariable("PDF_TEST_OUTPUT");
        if (output is not null)
        {
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output, $"backend-di-{count}.pdf"), bytes);
        }
    }

    [Theory]
    [InlineData("ACTEUR", 50, true, 200)]
    [InlineData("ACTEUR", 42, true, 409)]
    [InlineData("AUTRE", 50, true, 404)]
    [InlineData("ACTEUR", 50, false, 404)]
    [InlineData("", 50, true, 401)]
    public async Task Endpoint_checks_access_and_returns_an_inline_pdf(string organisation, int state, bool exists, int expected)
    {
        var builder = WebApplication.CreateBuilder();
        builder.WebHost.UseTestServer();
        var dossier = Sample();
        dossier.Etat = state;
        var dossiers = new Mock<IDossierService>();
        dossiers.Setup(s => s.GetDossierByIdAsync(dossier.ID)).ReturnsAsync(exists ? dossier : null!);
        var user = new Mock<ICurrentUserService>();
        user.SetupGet(u => u.OrganisationCode).Returns(organisation);
        user.SetupGet(u => u.UserName).Returns("test");
        builder.Services.AddSingleton(dossiers.Object);
        builder.Services.AddSingleton(user.Object);
        builder.Services.AddSingleton<DeclarationPdfDocument>();
        builder.Services.AddDbContext<DossierDbContext>(o => o.UseInMemoryDatabase(Guid.NewGuid().ToString()));
        await using var app = builder.Build();
        app.MapDeclarationPdf();
        await app.StartAsync();
        using var client = app.GetTestClient();
        using var response = await client.GetAsync($"/api/v1/dossiers/{dossier.ID}/pdf");
        Assert.Equal(expected, (int)response.StatusCode);
        if (expected == 200)
        {
            Assert.Equal("application/pdf", response.Content.Headers.ContentType?.MediaType);
            Assert.Equal("inline", response.Content.Headers.ContentDisposition?.DispositionType);
            Assert.True(response.Headers.CacheControl?.NoStore);
            Assert.Equal("%PDF-", Encoding.ASCII.GetString((await response.Content.ReadAsByteArrayAsync())[..5]));
        }
    }

    private static DossierDto Sample() => new()
    {
        ID = Guid.Parse("9bc18774-f01a-4f4c-936e-15e1b940aace"), NoDossier = "ASI-TEST-0001-FL",
        Regime = "ASI", Etat = 50, Transitaire = "ACTEUR", OCRE = "ACTEUR",
        ImportateurNom = "Import Bêta SARL", ImportateurAdresse = "Brazzaville", ImportateurPays = "CG",
        ImportateurNIU = "NIU-IMP-BETA", ExportateurNom = "Fleuve Équipements", ExportateurAdresse = "Libreville",
        ExportateurPays = "GA", ModeDeTransport = "FL", CreerLe = new(2026, 8, 6), ModifierLe = new(2026, 8, 26),
        DateDebut = new(2026, 8, 26), DateFin = new(2027, 8, 26),
        Commandes = [new()
        {
            NoFacture = "TEST", Intitule = "TEST", DestinationFinale = "CG", DomicilAgence = "TEST", DomicilNoCompte = "TEST",
            FretFCFA = 210000, AssuranceFCFA = 300000, AutresChargesFCFA = 0,
            LignesCommandes = [new() { MasseBrute = 310, MasseNette = 286, Volume = 22, ValeurFCFA = 21120000 }]
        }]
    };
}
