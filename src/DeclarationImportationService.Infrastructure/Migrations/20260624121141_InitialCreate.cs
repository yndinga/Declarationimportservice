using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DeclarationImportationService.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CarnetAdresses",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Organisation = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NIU = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Adresse = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Pays = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Coordonnees = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    RaisonSociale = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    NoRC = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    NoCodeActivite = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CarnetAdresses", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Corridors",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Corridors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Departements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Departements", x => x.Id);
                    table.UniqueConstraint("AK_Departements_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Devises",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Devises", x => x.Id);
                    table.UniqueConstraint("AK_Devises_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "DivisionTariffaires",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ChapitreId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DivisionTariffaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Etats",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Libelle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CodeEcran = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Etats", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Incoterms",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Incoterms", x => x.Id);
                    table.UniqueConstraint("AK_Incoterms_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "ModeDeTransports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ModeDeTransports", x => x.Id);
                    table.UniqueConstraint("AK_ModeDeTransports_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Pays",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(3)", maxLength: 3, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pays", x => x.Id);
                    table.UniqueConstraint("AK_Pays_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Routes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Routes", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RoutesNationales",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RoutesNationales", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Section",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Section", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SectionTariffaires",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SectionTariffaires", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TauxDeChanges",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DeviseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Source = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Taux = table.Column<decimal>(type: "decimal(20,5)", nullable: false),
                    ValideDe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TauxDeChanges", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Troncons",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    CorridorId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    RouteId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Troncons", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TypeTransports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TypeTransports", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "UniteDeChargements",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UniteDeChargements", x => x.Id);
                    table.UniqueConstraint("AK_UniteDeChargements_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "UniteStatistiques",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UniteStatistiques", x => x.Id);
                    table.UniqueConstraint("AK_UniteStatistiques_Code", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "BureauxDouanes",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ModuleId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BureauxDouanes", x => x.Id);
                    table.UniqueConstraint("AK_BureauxDouanes_Code", x => x.Code);
                    table.ForeignKey(
                        name: "FK_BureauxDouanes_ModeDeTransports_ModuleId",
                        column: x => x.ModuleId,
                        principalTable: "ModeDeTransports",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "IncotermsModeDeTransports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ModeDeTransportId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    IncotermId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_IncotermsModeDeTransports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_IncotermsModeDeTransports_Incoterms_IncotermId",
                        column: x => x.IncotermId,
                        principalTable: "Incoterms",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_IncotermsModeDeTransports_ModeDeTransports_ModeDeTransportId",
                        column: x => x.ModeDeTransportId,
                        principalTable: "ModeDeTransports",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Aeroports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PaysId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aeroports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aeroports_Pays_PaysId",
                        column: x => x.PaysId,
                        principalTable: "Pays",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Dossiers",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoDossier = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Etat = table.Column<int>(type: "int", nullable: false),
                    Transitaire = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    ImportateurNom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurAdresse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurPays = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    ImportateurNIU = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurCoordonnees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurRaisonSociale = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurNoRC = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ImportateurNoCodeActivite = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExportateurNom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExportateurAdresse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExportateurPays = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    ExportateurCoordonnees = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExportateurRaisonSociale = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateDebut = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    DateFin = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    NotifierSMS = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OCRE = table.Column<string>(type: "nvarchar(10)", nullable: false, defaultValue: ""),
                    PCRE = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Regime = table.Column<string>(type: "nvarchar(10)", nullable: false),
                    Departement = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    ModeDeTransport = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dossiers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Dossiers_Departements_Departement",
                        column: x => x.Departement,
                        principalTable: "Departements",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Dossiers_ModeDeTransports_ModeDeTransport",
                        column: x => x.ModeDeTransport,
                        principalTable: "ModeDeTransports",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Dossiers_Pays_ExportateurPays",
                        column: x => x.ExportateurPays,
                        principalTable: "Pays",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Dossiers_Pays_ImportateurPays",
                        column: x => x.ImportateurPays,
                        principalTable: "Pays",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Ports",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Nom = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    PaysId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    Type = table.Column<string>(type: "nvarchar(2)", maxLength: 2, nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ports", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ports_Pays_PaysId",
                        column: x => x.PaysId,
                        principalTable: "Pays",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "ChapitreTariffaires",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    SectionTarifaireId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ChapitreTariffaires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ChapitreTariffaires_SectionTariffaires_SectionTarifaireId",
                        column: x => x.SectionTarifaireId,
                        principalTable: "SectionTariffaires",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Commandes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    NoFacture = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Intitule = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    Incoterm = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    Devise = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    PaysProvenance = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    PaysDebarquement = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    PaysDestination = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    DestinationFinale = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    RelationsFournisseur = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    BureauDouane = table.Column<string>(type: "nvarchar(10)", nullable: true),
                    UniteDeChargement = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    DomicilBanque = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DomicilAgence = table.Column<string>(type: "nvarchar(250)", nullable: true),
                    DomicilNoCompte = table.Column<string>(type: "nvarchar(250)", nullable: false),
                    FretDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    FretFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AssuranceDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AssuranceFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AutresChargesDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    AutresChargesFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    MasseBrute = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    MasseNette = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurDevise = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    ValeurFCFA = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    Volume = table.Column<decimal>(type: "decimal(18,5)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Commandes", x => x.ID);
                    table.ForeignKey(
                        name: "FK_Commandes_BureauxDouanes_BureauDouane",
                        column: x => x.BureauDouane,
                        principalTable: "BureauxDouanes",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_Devises_Devise",
                        column: x => x.Devise,
                        principalTable: "Devises",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Commandes_Incoterms_Incoterm",
                        column: x => x.Incoterm,
                        principalTable: "Incoterms",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_Pays_PaysDebarquement",
                        column: x => x.PaysDebarquement,
                        principalTable: "Pays",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_Pays_PaysDestination",
                        column: x => x.PaysDestination,
                        principalTable: "Pays",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_Pays_PaysProvenance",
                        column: x => x.PaysProvenance,
                        principalTable: "Pays",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Commandes_UniteDeChargements_UniteDeChargement",
                        column: x => x.UniteDeChargement,
                        principalTable: "UniteDeChargements",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "VisaDossiers",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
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
                    table.PrimaryKey("PK_VisaDossiers", x => x.ID);
                    table.ForeignKey(
                        name: "FK_VisaDossiers_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "CategoriesTarifaires",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ChapitreId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_CategoriesTarifaires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_CategoriesTarifaires_ChapitreTariffaires_ChapitreId",
                        column: x => x.ChapitreId,
                        principalTable: "ChapitreTariffaires",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Aeriens",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    AeroportEmbarquement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AeroportDebarquement = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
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
                name: "Documents",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    DossierId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    ObjectKey = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    ContentType = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    FileSize = table.Column<long>(type: "bigint", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Documents", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Documents_Commandes_CommandeId",
                        column: x => x.CommandeId,
                        principalTable: "Commandes",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Documents_Dossiers_DossierId",
                        column: x => x.DossierId,
                        principalTable: "Dossiers",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Fluvials",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    FleuveEmbarquement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FleuveDebarquement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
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
                    PositionTarifaire = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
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
                    UniteStatistique = table.Column<string>(type: "nvarchar(20)", nullable: true),
                    PaysOrigne = table.Column<string>(type: "nvarchar(3)", nullable: true),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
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
                    table.ForeignKey(
                        name: "FK_LignesCommandes_Pays_PaysOrigne",
                        column: x => x.PaysOrigne,
                        principalTable: "Pays",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_LignesCommandes_UniteStatistiques_UniteStatistique",
                        column: x => x.UniteStatistique,
                        principalTable: "UniteStatistiques",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Maritimes",
                columns: table => new
                {
                    ID = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    CommandeId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    PortEmbarquement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    PortDebarquement = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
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
                    RouteNationale = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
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

            migrationBuilder.CreateTable(
                name: "PositionTariffaires",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Code = table.Column<string>(type: "nvarchar(11)", maxLength: 11, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    CategorieId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    UniteStatistiqueId = table.Column<Guid>(type: "uniqueidentifier", nullable: true),
                    Actif = table.Column<bool>(type: "bit", nullable: false),
                    CreerLe = table.Column<DateTime>(type: "datetime2(0)", nullable: false),
                    ModifierLe = table.Column<DateTime>(type: "datetime2(0)", nullable: true),
                    CreerPar = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModifierPar = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PositionTariffaires", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PositionTariffaires_CategoriesTarifaires_CategorieId",
                        column: x => x.CategorieId,
                        principalTable: "CategoriesTarifaires",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_PositionTariffaires_UniteStatistiques_UniteStatistiqueId",
                        column: x => x.UniteStatistiqueId,
                        principalTable: "UniteStatistiques",
                        principalColumn: "Id");
                });

            migrationBuilder.InsertData(
                table: "Departements",
                columns: new[] { "Id", "Actif", "Code", "CreerLe", "CreerPar", "ModifierLe", "ModifierPar", "Nom" },
                values: new object[,]
                {
                    { new Guid("2e29ede3-98da-45d2-89ce-fb0a9754b368"), true, "PLA", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Plateaux" },
                    { new Guid("3062ec69-2049-4af8-9e9a-078aca8adc0a"), true, "DJL", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "DJOUE-LEFINI" },
                    { new Guid("3f987782-2d8e-473a-b192-8c0d74169ce7"), true, "KOU", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Kouilou" },
                    { new Guid("4d7cc6ee-12b2-4c6b-a0ff-7ef2c935cd69"), true, "LEK", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Lékoumou" },
                    { new Guid("6c4076a5-88b9-4d62-8a4c-6c7799c7851f"), true, "NKA", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "NKENI-ALIMA" },
                    { new Guid("72b41fc4-b5ac-4d35-b192-b05be41b98a2"), true, "CUV", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Cuvette" },
                    { new Guid("748de4bf-2eb2-4de4-96e9-b30708c1435f"), true, "PNR", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Pointe-Noire" },
                    { new Guid("93dafd21-293d-4ad4-9587-95253696f9d8"), true, "CGO", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "CONGO-OUBANGUI" },
                    { new Guid("a1994431-e256-4694-a5a6-e51e07abbeab"), true, "LIK", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Likouala" },
                    { new Guid("bc5fe015-b1e3-4f56-a2c5-a9b859b75c4f"), true, "BZV", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Brazzaville" },
                    { new Guid("c64d2f9e-89a3-4c68-8201-c3d081aa98b1"), true, "POO", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Pool" },
                    { new Guid("cdc5f6a8-cd85-4ff2-a304-8649250c7004"), true, "NIA", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Niari" },
                    { new Guid("d13ade94-bff6-4b49-b15d-6c15fc3f67a6"), true, "BOU", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Bouenza" },
                    { new Guid("f80e1215-400a-4f23-89b7-495e073bb9ba"), true, "SAN", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Sangha" },
                    { new Guid("faadf3b6-c26e-41b6-bcb6-1ef5347d65b6"), true, "CUO", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Cuvette-Ouest" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aeriens_CommandeId",
                table: "Aeriens",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Aeroports_Code",
                table: "Aeroports",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Aeroports_PaysId",
                table: "Aeroports",
                column: "PaysId");

            migrationBuilder.CreateIndex(
                name: "IX_BureauxDouanes_Code",
                table: "BureauxDouanes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_BureauxDouanes_ModuleId",
                table: "BureauxDouanes",
                column: "ModuleId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriesTarifaires_ChapitreId",
                table: "CategoriesTarifaires",
                column: "ChapitreId");

            migrationBuilder.CreateIndex(
                name: "IX_CategoriesTarifaires_Code",
                table: "CategoriesTarifaires",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChapitreTariffaires_Code",
                table: "ChapitreTariffaires",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ChapitreTariffaires_SectionTarifaireId",
                table: "ChapitreTariffaires",
                column: "SectionTarifaireId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_BureauDouane",
                table: "Commandes",
                column: "BureauDouane");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_Devise",
                table: "Commandes",
                column: "Devise");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_DossierId",
                table: "Commandes",
                column: "DossierId");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_Incoterm",
                table: "Commandes",
                column: "Incoterm");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_PaysDebarquement",
                table: "Commandes",
                column: "PaysDebarquement");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_PaysDestination",
                table: "Commandes",
                column: "PaysDestination");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_PaysProvenance",
                table: "Commandes",
                column: "PaysProvenance");

            migrationBuilder.CreateIndex(
                name: "IX_Commandes_UniteDeChargement",
                table: "Commandes",
                column: "UniteDeChargement");

            migrationBuilder.CreateIndex(
                name: "IX_Corridors_Code",
                table: "Corridors",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Departements_Code",
                table: "Departements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Devises_Code",
                table: "Devises",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DivisionTariffaires_Code",
                table: "DivisionTariffaires",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Documents_CommandeId",
                table: "Documents",
                column: "CommandeId");

            migrationBuilder.CreateIndex(
                name: "IX_Documents_DossierId",
                table: "Documents",
                column: "DossierId");

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_Departement",
                table: "Dossiers",
                column: "Departement");

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_ExportateurPays",
                table: "Dossiers",
                column: "ExportateurPays");

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_ImportateurPays",
                table: "Dossiers",
                column: "ImportateurPays");

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_ModeDeTransport",
                table: "Dossiers",
                column: "ModeDeTransport");

            migrationBuilder.CreateIndex(
                name: "IX_Dossiers_NoDossier",
                table: "Dossiers",
                column: "NoDossier",
                unique: true,
                filter: "[NoDossier] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_Etats_CodeEcran",
                table: "Etats",
                column: "CodeEcran",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Fluvials_CommandeId",
                table: "Fluvials",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Incoterms_Code",
                table: "Incoterms",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_IncotermsModeDeTransports_IncotermId",
                table: "IncotermsModeDeTransports",
                column: "IncotermId");

            migrationBuilder.CreateIndex(
                name: "IX_IncotermsModeDeTransports_ModeDeTransportId",
                table: "IncotermsModeDeTransports",
                column: "ModeDeTransportId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommandes_CommandeId",
                table: "LignesCommandes",
                column: "CommandeId");

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommandes_PaysOrigne",
                table: "LignesCommandes",
                column: "PaysOrigne");

            migrationBuilder.CreateIndex(
                name: "IX_LignesCommandes_UniteStatistique",
                table: "LignesCommandes",
                column: "UniteStatistique");

            migrationBuilder.CreateIndex(
                name: "IX_Maritimes_CommandeId",
                table: "Maritimes",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ModeDeTransports_Code",
                table: "ModeDeTransports",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pays_Code",
                table: "Pays",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ports_Code",
                table: "Ports",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Ports_PaysId",
                table: "Ports",
                column: "PaysId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionTariffaires_CategorieId",
                table: "PositionTariffaires",
                column: "CategorieId");

            migrationBuilder.CreateIndex(
                name: "IX_PositionTariffaires_Code",
                table: "PositionTariffaires",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PositionTariffaires_UniteStatistiqueId",
                table: "PositionTariffaires",
                column: "UniteStatistiqueId");

            migrationBuilder.CreateIndex(
                name: "IX_Routes_Code",
                table: "Routes",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RoutesNationales_Code",
                table: "RoutesNationales",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Routiers_CommandeId",
                table: "Routiers",
                column: "CommandeId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Section_Code",
                table: "Section",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SectionTariffaires_Code",
                table: "SectionTariffaires",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Troncons_Code",
                table: "Troncons",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_TypeTransports_Code",
                table: "TypeTransports",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UniteDeChargements_Code",
                table: "UniteDeChargements",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_UniteStatistiques_Code",
                table: "UniteStatistiques",
                column: "Code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_VisaDossiers_DossierId",
                table: "VisaDossiers",
                column: "DossierId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Aeriens");

            migrationBuilder.DropTable(
                name: "Aeroports");

            migrationBuilder.DropTable(
                name: "CarnetAdresses");

            migrationBuilder.DropTable(
                name: "Corridors");

            migrationBuilder.DropTable(
                name: "DivisionTariffaires");

            migrationBuilder.DropTable(
                name: "Documents");

            migrationBuilder.DropTable(
                name: "Etats");

            migrationBuilder.DropTable(
                name: "Fluvials");

            migrationBuilder.DropTable(
                name: "IncotermsModeDeTransports");

            migrationBuilder.DropTable(
                name: "LignesCommandes");

            migrationBuilder.DropTable(
                name: "Maritimes");

            migrationBuilder.DropTable(
                name: "Ports");

            migrationBuilder.DropTable(
                name: "PositionTariffaires");

            migrationBuilder.DropTable(
                name: "Routes");

            migrationBuilder.DropTable(
                name: "RoutesNationales");

            migrationBuilder.DropTable(
                name: "Routiers");

            migrationBuilder.DropTable(
                name: "Section");

            migrationBuilder.DropTable(
                name: "TauxDeChanges");

            migrationBuilder.DropTable(
                name: "Troncons");

            migrationBuilder.DropTable(
                name: "TypeTransports");

            migrationBuilder.DropTable(
                name: "VisaDossiers");

            migrationBuilder.DropTable(
                name: "CategoriesTarifaires");

            migrationBuilder.DropTable(
                name: "UniteStatistiques");

            migrationBuilder.DropTable(
                name: "Commandes");

            migrationBuilder.DropTable(
                name: "ChapitreTariffaires");

            migrationBuilder.DropTable(
                name: "BureauxDouanes");

            migrationBuilder.DropTable(
                name: "Devises");

            migrationBuilder.DropTable(
                name: "Dossiers");

            migrationBuilder.DropTable(
                name: "Incoterms");

            migrationBuilder.DropTable(
                name: "UniteDeChargements");

            migrationBuilder.DropTable(
                name: "SectionTariffaires");

            migrationBuilder.DropTable(
                name: "Departements");

            migrationBuilder.DropTable(
                name: "ModeDeTransports");

            migrationBuilder.DropTable(
                name: "Pays");
        }
    }
}
