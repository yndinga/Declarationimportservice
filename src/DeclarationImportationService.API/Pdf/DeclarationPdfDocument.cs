using System.Globalization;
using DeclarationImportationService.Application.DTOs;
using VisaDossier = DeclarationImportationService.Domain.Models.VisaDossier;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;
using QRCoder;

namespace DeclarationImportationService.API.Pdf;

public sealed record DeclarationPdfData(
    DossierDto Dossier, IReadOnlyList<VisaDossier> Visas,
    string ModeTransport, string ImportateurPays, string ExportateurPays, string VerificationUrl);

/// <summary>Server-side, vector PDF layout. No browser, HTML or external asset requests.</summary>
public sealed class DeclarationPdfDocument
{
    private static readonly object FontLock = new();
    private readonly string assets;
    private static readonly CultureInfo French = CultureInfo.GetCultureInfo("fr-FR");

    public DeclarationPdfDocument()
    {
        assets = Path.Combine(AppContext.BaseDirectory, "Assets", "Pdf");
        lock (FontLock)
            GlobalFontSettings.FontResolver ??= new DeclarationFontResolver();
    }

    public byte[] Generate(DeclarationPdfData data)
    {
        var dossier = data.Dossier;
        var document = new Document();
        document.Info.Title = $"{dossier.Regime} - {dossier.NoDossier}";
        document.Info.Author = "GUOT";
        document.Styles[StyleNames.Normal]!.Font.Name = "Liberation Sans";
        document.Styles[StyleNames.Normal]!.Font.Size = 9;
        document.Styles[StyleNames.Normal]!.ParagraphFormat.SpaceAfter = Unit.FromMillimeter(1.5);

        var section = document.AddSection();
        section.PageSetup.PageFormat = PageFormat.A4;
        section.PageSetup.TopMargin = Unit.FromMillimeter(8);
        section.PageSetup.LeftMargin = Unit.FromMillimeter(8);
        section.PageSetup.RightMargin = Unit.FromMillimeter(8);
        section.PageSetup.BottomMargin = Unit.FromMillimeter(32);
        section.PageSetup.FooterDistance = Unit.FromMillimeter(7);

        var header = Table(section, 81, 113);
        var row = header.AddRow();
        Center(row.Cells[0].AddParagraph("MINISTÈRE DES TRANSPORTS, DE L'AVIATION CIVILE\nET DE LA MARINE MARCHANDE"), 7, true);
        var logo = row.Cells[0].AddParagraph();
        logo.Format.Alignment = ParagraphAlignment.Center;
        logo.AddImage(Asset("guot-logo.png")).Width = Unit.FromMillimeter(60);
        Center(row.Cells[0].AddParagraph("+242 06 665 19 04  |  1153  |  contact@guot.org\nwww.guot.org | Pointe-Noire"), 6);
        var republic = row.Cells[1].AddParagraph("RÉPUBLIQUE DU CONGO\nUnité * Travail * Progrès");
        republic.Format.Alignment = ParagraphAlignment.Right;
        republic.Format.Font.Bold = true;
        var title = row.Cells[1].AddParagraph("DOSSIER DE PRÉ DÉDOUANEMENT DES\nOPÉRATIONS TRANSFRONTALIÈRES");
        Center(title, 13, true);
        title.Format.SpaceBefore = Unit.FromMillimeter(9);
        var mode = row.Cells[1].AddParagraph(data.ModeTransport);
        mode.Format.Alignment = ParagraphAlignment.Right;
        mode.Format.Font.Bold = true;

        var identification = section.AddParagraph();
        identification.Format.SpaceBefore = Unit.FromMillimeter(3);
        identification.AddFormattedText(dossier.Regime?.Trim().ToUpperInvariant() == "ASI"
            ? "1 - Attestation de sollicitation d'importation N° : "
            : "1 - Déclaration électronique d'importation N° : ", TextFormat.Bold);
        identification.AddFormattedText(Value(dossier.NoDossier), TextFormat.Bold);
        section.AddParagraph($"Créée le {Date(dossier.CreerLe)}     •     Soumise par : {Value(dossier.Transitaire)}");

        var actors = Table(section, 64.666, 64.667, 64.667);
        actors.Borders.Width = 0.6;
        var actorHeaders = actors.AddRow();
        actorHeaders.HeadingFormat = true;
        foreach (var (name, i) in new[] { "IMPORTATEUR", "EXPORTATEUR", "TRANSITAIRE" }.Select((name, i) => (name, i)))
            Center(actorHeaders.Cells[i].AddParagraph(name), 9, true);
        var actorRow = actors.AddRow();
        actorRow.Height = Unit.FromMillimeter(36);
        Actor(actorRow.Cells[0], dossier.ImportateurNom, dossier.ImportateurAdresse, data.ImportateurPays, dossier.ImportateurNIU);
        Actor(actorRow.Cells[1], dossier.ExportateurNom, dossier.ExportateurAdresse, data.ExportateurPays, null);
        Actor(actorRow.Cells[2], dossier.Transitaire, null, null, null);

        Heading(section, "VISAS DES PARTENAIRES");
        var visas = Table(section, 87, 18, 43, 46);
        visas.Borders.Width = 0.6;
        var visaHeaders = visas.AddRow();
        visaHeaders.HeadingFormat = true;
        foreach (var (name, i) in new[] { "Partenaire", "Visa", "Licence", "Validé le" }.Select((name, i) => (name, i)))
            visaHeaders.Cells[i].AddParagraph(name).Format.Font.Bold = true;
        foreach (var visa in data.Visas)
        {
            var visaRow = visas.AddRow();
            visaRow.Cells[0].AddParagraph(Value(visa.Partenaire));
            visaRow.Cells[1].AddParagraph(visa.VisaOK ? "Oui" : "Non");
            visaRow.Cells[2].AddParagraph(Value(visa.Licence));
            visaRow.Cells[3].AddParagraph(visa.VisaOK ? Date(visa.Timestamp) : "-");
        }
        if (data.Visas.Count == 0)
        {
            var empty = visas.AddRow();
            empty.Cells[0].MergeRight = 3;
            empty.Cells[0].AddParagraph("Aucun visa partenaire");
        }

        Heading(section, "VALORISATION DE LA DÉCLARATION");
        var commandes = dossier.Commandes?.ToArray() ?? [];
        var lignes = commandes.SelectMany(c => c.LignesCommandes).ToArray();
        decimal Amount(Func<CommandeDetailDto, decimal?> value) => commandes.Sum(c => value(c) ?? 0);
        var marchandise = commandes.Sum(c => c.LignesCommandes.Any(l => l.ValeurFCFA.HasValue)
            ? c.LignesCommandes.Sum(l => l.ValeurFCFA ?? 0) : c.ValeurFCFA ?? 0);
        var fret = Amount(c => c.FretFCFA);
        var assurance = Amount(c => c.AssuranceFCFA);
        var charges = Amount(c => c.AutresChargesFCFA);
        var totals = Table(section, 70, 23, 5, 59, 37);
        void Total(string left, string value, string right, decimal amount, bool bold = false)
        {
            var r = totals.AddRow();
            r.Cells[0].AddParagraph(left);
            r.Cells[1].AddParagraph(value).Format.Alignment = ParagraphAlignment.Right;
            r.Cells[3].AddParagraph(right);
            r.Cells[4].AddParagraph($"{Number(amount)} F CFA").Format.Alignment = ParagraphAlignment.Right;
            if (bold) r.Format.Font.Bold = true;
        }
        Total("Nombre de commandes saisies", commandes.Length.ToString(), "Fret", fret);
        Total("Nombre d'articles déclarés", lignes.Length.ToString(), "Assurance", assurance);
        Total("Masse brute totale", $"{Number(lignes.Sum(l => l.MasseBrute ?? 0))} KG", "Autres charges", charges);
        Total("Masse nette totale", $"{Number(lignes.Sum(l => l.MasseNette ?? 0))} KG", "Valeur de la marchandise", marchandise);
        Total("Volume total", $"{Number(lignes.Sum(l => l.Volume ?? 0))} m³", "VALEUR TOTALE", marchandise + fret + assurance + charges, true);

        var validity = section.AddParagraph($"Déclaration valable du {Date(dossier.DateDebut)} au {Date(dossier.DateFin)}");
        validity.Format.Font.Bold = true;
        validity.Format.SpaceBefore = Unit.FromMillimeter(3);
        validity.Format.KeepWithNext = true;

        var certification = Table(section, 44, 45, 105);
        var certificationRow = certification.AddRow();
        using var qr = QRCodeGenerator.GenerateQrCode(data.VerificationUrl, QRCodeGenerator.ECCLevel.M);
        using var bitmap = new BitmapByteQRCode(qr);
        var qrParagraph = certificationRow.Cells[0].AddParagraph();
        qrParagraph.Format.Alignment = ParagraphAlignment.Center;
        qrParagraph.AddImage("base64:" + Convert.ToBase64String(bitmap.GetGraphic(8))).Width = Unit.FromMillimeter(36);
        Center(certificationRow.Cells[0].AddParagraph("Vérification de la déclaration\n" + Value(dossier.NoDossier)), 6.5);
        Center(certificationRow.Cells[2].AddParagraph($"Fait à Pointe-Noire, le {Date(dossier.ModifierLe == default ? dossier.CreerLe : dossier.ModifierLe)}"), 9);
        Center(certificationRow.Cells[2].AddParagraph("Le Directeur Général du\nGuichet Unique des Opérations Transfrontalières"), 9);
        var signature = certificationRow.Cells[2].AddParagraph();
        signature.Format.Alignment = ParagraphAlignment.Center;
        signature.AddImage(Asset("signature-directeur-general.jpg")).Width = Unit.FromMillimeter(60);

        AddFooter(section);
        var renderer = new PdfDocumentRenderer { Document = document };
        renderer.RenderDocument();
        using var output = new MemoryStream();
        renderer.PdfDocument.Save(output, false);
        return output.ToArray();
    }

    private string Asset(string file) => Path.Combine(assets, file);
    private static string Value(string? value) => string.IsNullOrWhiteSpace(value) ? "-" : value.Trim();
    private static string Date(DateTime? date) => date is null || date == default(DateTime) ? "-" : date.Value.ToString("dd/MM/yyyy", French);
    private static string Number(decimal value) => value.ToString("N0", French).Replace('\u202f', ' ').Replace('\u00a0', ' ');

    private static Table Table(Section section, params double[] widths)
    {
        var table = section.AddTable();
        table.Rows.LeftIndent = Unit.Zero;
        table.TopPadding = Unit.FromMillimeter(1);
        table.BottomPadding = Unit.FromMillimeter(1);
        foreach (var width in widths) table.AddColumn(Unit.FromMillimeter(width));
        return table;
    }

    private static void Center(Paragraph paragraph, double size, bool bold = false)
    {
        paragraph.Format.Alignment = ParagraphAlignment.Center;
        paragraph.Format.Font.Size = size;
        paragraph.Format.Font.Bold = bold;
    }

    private static void Actor(Cell cell, string? name, string? address, string? country, string? niu)
    {
        cell.AddParagraph(Value(name)).Format.Font.Bold = true;
        if (!string.IsNullOrWhiteSpace(address)) cell.AddParagraph(address);
        if (!string.IsNullOrWhiteSpace(country)) cell.AddParagraph(country);
        if (!string.IsNullOrWhiteSpace(niu)) cell.AddParagraph("NIU : " + niu);
    }

    private static void Heading(Section section, string text)
    {
        var paragraph = section.AddParagraph(text);
        Center(paragraph, 9, true);
        paragraph.Format.SpaceBefore = Unit.FromMillimeter(3);
        paragraph.Format.SpaceAfter = Unit.FromMillimeter(1);
        paragraph.Format.Borders.Width = 0.6;
        paragraph.Format.KeepWithNext = true;
    }

    private void AddFooter(Section section)
    {
        var footer = section.Footers.Primary;
        Center(footer.AddParagraph("L'authenticité et les détails de ce document peuvent être consultés dans la plateforme du GUOT - http://www.guot.cg"), 6.5);
        var motto = footer.AddParagraph("« La Digitalisation c'est nous, l'Usage c'est vous »");
        Center(motto, 8, true);
        motto.Format.Font.Color = Colors.DarkGreen;
        motto.Format.Borders.Bottom.Width = 0.6;
        var table = footer.AddTable();
        table.AddColumn(Unit.FromMillimeter(31));
        table.AddColumn(Unit.FromMillimeter(163));
        var row = table.AddRow();
        row.Cells[0].AddParagraph().AddImage(Asset("certifications-iso-9001-27001.jpg")).Width = Unit.FromMillimeter(28);
        row.Cells[1].VerticalAlignment = VerticalAlignment.Center;
        Center(row.Cells[1].AddParagraph("NIU : M2014110000720079 - RCCM : RCCMCG/PNR/14B742\nADRESSE : Rue Kouvanga MAKOSSO, CQ 101 Centre-Ville A.\nTÉL. : 06 665 19 04 - B.P. : 1153 - Pointe-Noire R. du Congo\nEmail : contact@guot.org ; contact.guot@gmail.com | Web : www.guot.cg"), 7);
        var page = footer.AddParagraph();
        page.Format.Alignment = ParagraphAlignment.Right;
        page.Format.Font.Size = 6;
        page.AddPageField();
        page.AddText(" / ");
        page.AddNumPagesField();
    }
}

internal sealed class DeclarationFontResolver : IFontResolver
{
    public FontResolverInfo ResolveTypeface(string familyName, bool bold, bool italic) =>
        new("LiberationSans-" + (bold ? italic ? "BoldItalic" : "Bold" : italic ? "Italic" : "Regular"));

    public byte[] GetFont(string faceName)
    {
        using var stream = typeof(DeclarationFontResolver).Assembly.GetManifestResourceStream(
            "DeclarationImportationService.API.Assets.Pdf.Fonts." + faceName + ".ttf")
            ?? throw new InvalidOperationException("Police PDF embarquée introuvable.");
        using var copy = new MemoryStream();
        stream.CopyTo(copy);
        return copy.ToArray();
    }
}
