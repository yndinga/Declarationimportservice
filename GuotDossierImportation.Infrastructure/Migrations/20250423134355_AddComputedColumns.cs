using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GuotDossierImportation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddComputedColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Dossiers",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoDossier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Etat = table.Column<int>(type: "int", nullable: false),
                    Transitaire = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Importateur = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Exportateur = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DateDebut = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    DateFin = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    Departement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Module = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dossiers", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoFacture = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Intitule = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Incoterm = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Devise = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaysProvenance = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaysDebarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PaysDestination = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DestinationFinale = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    RelationsFournisseur = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    BureauDedouanement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DomicilBanque = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DomicilNoCompte = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    FretDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    FretFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AssuranceDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AssuranceFCFA = table.Column<long>(type: "bigint", nullable: true),
                    AutresChargesDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AutresChargesFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    MasseBrute = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    MasseNette = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    Volume = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Commandes_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Aeriens",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AeroportEmbarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AeroportDebarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aeriens", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Aeriens_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fluvials",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FleuveEmbarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FleuveDebarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Fluvials", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Fluvials_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LignesCommandes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoLigne = table.Column<int>(type: "int", nullable: false),
                    PositionTarifaire = table.Column<int>(type: "int", nullable: false),
                    Désignation = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Marque = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Colisage = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    MasseBrute = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    MasseNette = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    Volume = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    Quantite = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    PrixUnitaire = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    UniteStatistique = table.Column<int>(type: "int", nullable: true),
                    PaysOrigne = table.Column<int>(type: "int", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LignesCommandes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_LignesCommandes_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Maritimes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PortEmbarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PortDebarquement = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Maritimes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Maritimes_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Routiers",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteNationale = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routiers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Routiers_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aeriens_CommandeId",
                table: "Aeriens",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_DossierId",
                table: "Commandes",
                column: "DossierId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_NoDossier",
                table: "Dossiers",
                column: "NoDossier",
                unique: true,
                filter: "[NoDossier] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Fluvials_CommandeId",
                table: "Fluvials",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommandes_CommandeId",
                table: "LignesCommandes",
                column: "CommandeId");

            migrationBuilder.CreateIndex(
                name: "IX_Maritimes_CommandeId",
                table: "Maritimes",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Routiers_CommandeId",
                table: "Routiers",
                column: "CommandeId",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aeriens");

            migrationBuilder.DropTable(
                name: "Fluvials");

            migrationBuilder.DropTable(
                name: "LignesCommandes");

            migrationBuilder.DropTable(
                name: "Maritimes");

            migrationBuilder.DropTable(
                name: "Routiers");

            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "Dossiers");
        }
    }
}
