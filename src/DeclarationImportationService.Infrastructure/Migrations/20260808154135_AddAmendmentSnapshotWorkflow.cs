using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddAmendmentSnapshotWorkflow : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
IF NOT EXISTS (SELECT 1 FROM [Etats] WHERE [Code] = 57)
BEGIN
    INSERT INTO [Etats] ([Id], [Code], [Libelle], [Description], [CodeEcran], [UsageUI], [Actif], [CreerLe], [ModifierLe], [CreerPar], [ModifierPar])
    VALUES ('F4E6C12F-8792-4F73-9E23-7F3C4DAB5757', 57, N'En cours d''amendement', N'Declaration ouverte avec amendement actif', N'ECA', N'Declaration bloquee pendant un amendement', 1, SYSUTCDATETIME(), NULL, N'System', NULL)
END");

            migrationBuilder.CreateTable(
                name: "Amendements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NumeroAmendement = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    TypeAmendement = table.Column<string>(type: "nvarchar(50)", nullable: false),
                    Etat = table.Column<int>(type: "int", nullable: false),
                    Motif = table.Column<string>(type: "nvarchar(1000)", nullable: true),
                    Observation = table.Column<string>(type: "nvarchar(2000)", nullable: true),
                    DateDemande = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    DateValidation = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Amendements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Amendements_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "AncienDossiers",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmendementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoDossier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    SnapshotVersion = table.Column<int>(type: "int", nullable: false),
                    SnapshotJson = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AncienDossiers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AncienDossiers_Amendements_AmendementId",
                        column: x => x.AmendementId,
                        principalTable: "Amendements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AncienDossiers_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistoriqueAmendements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmendementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Action = table.Column<string>(type: "nvarchar(100)", nullable: false),
                    Champ = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    AncienneValeur = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NouvelleValeur = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Auteur = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    DateAction = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriqueAmendements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistoriqueAmendements_Amendements_AmendementId",
                        column: x => x.AmendementId,
                        principalTable: "Amendements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "VisaAmendements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AmendementId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Partenaire = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    Organisation = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    VisaOK = table.Column<bool>(type: "bit", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Licence = table.Column<string>(type: "nvarchar(500)", nullable: true),
                    Timestamp = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    VisaContenue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_VisaAmendements", x => x.Id);
                    table.ForeignKey(
                        name: "FK_VisaAmendements_Amendements_AmendementId",
                        column: x => x.AmendementId,
                        principalTable: "Amendements",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Amendements_DossierId",
                table: "Amendements",
                column: "DossierId");

            migrationBuilder.CreateIndex(
                name: "IX_Amendements_NumeroAmendement",
                table: "Amendements",
                column: "NumeroAmendement",
                unique: true,
                filter: "[NumeroAmendement] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_AncienDossiers_AmendementId",
                table: "AncienDossiers",
                column: "AmendementId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AncienDossiers_DossierId",
                table: "AncienDossiers",
                column: "DossierId");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriqueAmendements_AmendementId",
                table: "HistoriqueAmendements",
                column: "AmendementId");

            migrationBuilder.CreateIndex(
                name: "IX_VisaAmendements_AmendementId",
                table: "VisaAmendements",
                column: "AmendementId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM [Etats] WHERE [Code] = 57 AND [CodeEcran] = N'ECA'");

            migrationBuilder.DropTable(
                name: "AncienDossiers");

            migrationBuilder.DropTable(
                name: "HistoriqueAmendements");

            migrationBuilder.DropTable(
                name: "VisaAmendements");

            migrationBuilder.DropTable(
                name: "Amendements");
        }
    }
}

