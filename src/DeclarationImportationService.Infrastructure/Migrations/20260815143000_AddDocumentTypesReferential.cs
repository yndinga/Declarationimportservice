using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations;

[DbContext(typeof(Data.DossierDbContext))]
[Migration("20260815143000_AddDocumentTypesReferential")]
public partial class AddDocumentTypesReferential : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "TypesDocuments",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                Code = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                Libelle = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                Actif = table.Column<bool>(type: "bit", nullable: false),
                CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
            },
            constraints: table => table.PrimaryKey("PK_TypesDocuments", x => x.Id));

        migrationBuilder.CreateIndex(
            name: "IX_TypesDocuments_Code",
            table: "TypesDocuments",
            column: "Code",
            unique: true);

        var created = new DateTime(2026, 8, 15, 0, 0, 0, DateTimeKind.Utc);
        migrationBuilder.InsertData(
            table: "TypesDocuments",
            columns: new[] { "Id", "Code", "Libelle", "Actif", "CreerLe", "ModifierLe", "CreerPar", "ModifierPar" },
            values: new object[,]
            {
                { Guid.Parse("D0C00001-0000-4000-8000-000000000001"), "FACTURE_FOURNISSEUR", "Facture Fournisseur", true, created, created, "System", "System" },
                { Guid.Parse("D0C00002-0000-4000-8000-000000000002"), "NOTE_COLISSAGE", "Note de colissage", true, created, created, "System", "System" },
                { Guid.Parse("D0C00003-0000-4000-8000-000000000003"), "FACTURE_FRET_FRAIS", "Facture Frêt et frais", true, created, created, "System", "System" },
                { Guid.Parse("D0C00004-0000-4000-8000-000000000004"), "AUTORISATION_CHARGEMENT", "Autorisation de chargement", true, created, created, "System", "System" },
                { Guid.Parse("D0C00005-0000-4000-8000-000000000005"), "ATTESTATION_ASSURANCE", "Attestation Assurance", true, created, created, "System", "System" },
                { Guid.Parse("D0C00006-0000-4000-8000-000000000006"), "LICENCE_IMPORTATION", "Licence d'importation", true, created, created, "System", "System" },
                { Guid.Parse("D0C00007-0000-4000-8000-000000000007"), "ATTESTATION_EXONERATION", "Attestation d'exonération", true, created, created, "System", "System" },
                { Guid.Parse("D0C00008-0000-4000-8000-000000000008"), "ATTESTATION_TAUX_REDUIT", "Attestation Taux réduit", true, created, created, "System", "System" },
                { Guid.Parse("D0C00009-0000-4000-8000-000000000009"), "CERTIFICAT_ORIGINE", "Certificat d'origine", true, created, created, "System", "System" },
                { Guid.Parse("D0C00010-0000-4000-8000-000000000010"), "CARTE_GRISE", "Carte Grise", true, created, created, "System", "System" },
                { Guid.Parse("D0C00011-0000-4000-8000-000000000011"), "CERTIFICAT_PHYTOSANITAIRE", "Certificat Phito-Sanitaire", true, created, created, "System", "System" },
                { Guid.Parse("D0C00012-0000-4000-8000-000000000012"), "INVENTAIRE", "Inventaire", true, created, created, "System", "System" },
                { Guid.Parse("D0C00013-0000-4000-8000-000000000013"), "CERTIFICAT_DEMENAGEMENT", "Certificat de déménagement", true, created, created, "System", "System" }
            });
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "TypesDocuments");
    }
}

